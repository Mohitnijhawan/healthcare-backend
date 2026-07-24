using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.RRModel.PrescriptionItem;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HealthCare.Application.Services
{
    public class PrescriptionService(IPrescriptionRepository prescriptionRepository, IMapper mapper, IUnitOfWork unitOfWork, IHttpContextService httpContextService, IDoctorRepository doctorRepository, IAppointmentRepository appointmentRepository, IPrescriptionItemRepository prescriptionItemRepository, IPatientRepository patientRepository,INotificationService notificationService,IAuthRepository authRepository,ICacheService cacheService) : IPrescriptionService
    {
        private const string PrescriptionCacheKey = "prescription";
        public async Task<Result<PrescriptionResponse>> CreatePrescription(
     PrescriptionRequest model)
        {
            using var transaction = unitOfWork.BeginTransaction();

            try
            {
                if (string.IsNullOrWhiteSpace(model.Diagnosis))
                {
                    return Result<PrescriptionResponse>
                        .Failure("Diagnosis is required", 400);
                }

                var userId = httpContextService.GetUserId();

                var doctor = await doctorRepository
                    .FirstOrDefaultAsync(x => x.UserId == userId);

                if (doctor is null)
                    return Result<PrescriptionResponse>.Failure("Doctor not found", 404);

                var appointment = await appointmentRepository
                    .GetByIdAsync(model.AppointmentId);

                if (appointment is null)
                    return Result<PrescriptionResponse>.Failure("Appointment not found", 404);

                if (appointment.DoctorId != doctor.Id)
                    return Result<PrescriptionResponse>.Failure("Unauthorized access", 403);

                if (appointment.Status != AppointmentStatus.Approved)
                    return Result<PrescriptionResponse>.Failure("Appointment not approved Cant make Prescription of Unapproved Appointment", 400);

                var exists = await prescriptionRepository
                    .FirstOrDefaultAsync(x => x.AppointmentId == model.AppointmentId);

                if (exists is not null)
                    return Result<PrescriptionResponse>.Failure("Prescription already exists", 400);

                var prescription = new Prescription
                {
                    AppointmentId = model.AppointmentId,
                    Diagnosis = model.Diagnosis,
                    Notes = model.Notes,
                    CreatedAt = DateTimeOffset.Now
                };

                await prescriptionRepository.AddAsync(prescription);
                await unitOfWork.SaveChangesAsync();

                var prescriptionItems = new List<PrescriptionItem>();

                foreach (var item in model.Medicines)
                {
                    var medicine = new PrescriptionItem
                    {
                        PrescriptionId = prescription.Id,
                        MedicineName = item.MedicineName,
                        Dosage = item.Dosage,
                        Frequency = item.Frequency,
                        Duration = item.Duration
                    };

                    prescriptionItems.Add(medicine);

                    await prescriptionItemRepository.AddAsync(medicine);
                }

                await unitOfWork.SaveChangesAsync();

                var patient = await patientRepository.GetByIdAsync(appointment.PatientId);

                if (patient is null)
                {
                    return Result<PrescriptionResponse>.Failure("Patient not found", 404);
                }

                await notificationService.SendNotification(
                    patient.UserId.ToString(),
                    "💊 Your prescription has been created. You can view and download it."
                );

                transaction.Commit();
                await cacheService.RemoveAsync(PrescriptionCacheKey);
                var response = new PrescriptionResponse
                {
                    Id = prescription.Id,
                    AppointmentId = prescription.AppointmentId,
                    Diagnosis = prescription.Diagnosis,
                    Notes = prescription.Notes,
                    CreatedAt = prescription.CreatedAt,
                    Medicines = prescriptionItems.Select(x => new PrescriptionItemResponse
                    {
                        Id = x.Id,
                        MedicineName = x.MedicineName,
                        Dosage = x.Dosage,
                        Frequency = x.Frequency,
                        Duration = x.Duration
                    }).ToList()
                };

                return Result<PrescriptionResponse>.Success(
                    response,
                    "Prescription created successfully",
                    201);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                return Result<PrescriptionResponse>.Failure(
                    ex.Message,
                    500);
            }
        }





        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPatientPrescriptionById(Guid id)
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (patient is null)
            {
                return Result<PatientPrescriptionFullDetailResponse>
                    .Failure("Patient not found", 404);
            }

            var prescription =
                await prescriptionRepository
                    .GetPatientPrescriptionById(
                        id,
                        patient.Id);

            if (prescription is null)
            {
                return Result<PatientPrescriptionFullDetailResponse>
                    .Failure("Prescription not found", 404);
            }

            var medicines =
                await prescriptionItemRepository
                    .GetPrescriptionItems(id);

            prescription.Medicines = medicines.ToList();

            return Result<PatientPrescriptionFullDetailResponse>
                .Success(
                    prescription,
                    "Prescription fetched successfully",
                    200);
        }

        public async Task<Result<IEnumerable<PatientPrescriptionResponse>>> GetPatientPrescriptions()
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (patient is null)
            {
                return Result<IEnumerable<PatientPrescriptionResponse>>
                    .Failure("Patient not found", 404);
            }

            var prescriptions = await prescriptionRepository
                .GetPatientPrescriptions(patient.Id);

            return Result<IEnumerable<PatientPrescriptionResponse>>
                .Success(
                    prescriptions,
                    "Prescriptions fetched successfully",
                    200);
        }


        public async Task<byte[]> DownloadPrescription(Guid id)
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (patient is null)
                throw new Exception("Patient not found");

            var prescription =
                await prescriptionRepository.GetPrescriptionForPdf(id, patient.Id);

            if (prescription is null)
                throw new Exception("Prescription not found or not authorized");

            var medicines =
                await prescriptionItemRepository.GetPrescriptionItems(id);

            prescription.Medicines = medicines.ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    // Header
                    page.Header()
                        .Background(Colors.Blue.Medium)
                        .Padding(15)
                        .Column(column =>
                        {
                            column.Item()
                                .AlignCenter()
                                .Text("HEALTHCARE MANAGEMENT SYSTEM")
                                .FontSize(24)
                                .FontColor(Colors.White)
                                .Bold();

                            column.Item()
                                .AlignCenter()
                                .Text("Medical Prescription")
                                .FontSize(14)
                                .FontColor(Colors.White);
                        });

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        col.Spacing(15);

                        // Doctor Information
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(info =>
                        {
                            info.Item().Text($"Doctor : {prescription.DoctorName}").Bold();
                            info.Item().Text($"Appointment Date : {prescription.AppointmentDate:dd MMM yyyy}");
                            info.Item().Text($"Prescription Date : {DateTime.Now:dd MMM yyyy hh:mm tt}");
                        });

                        // Diagnosis
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(d =>
                        {
                            d.Item()
                                .Text("Diagnosis")
                                .FontSize(15)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            d.Item().Text(prescription.Diagnosis);

                            d.Item().PaddingTop(10);

                            d.Item()
                                .Text("Doctor Notes")
                                .FontSize(15)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            d.Item().Text(
                                string.IsNullOrWhiteSpace(prescription.Notes)
                                    ? "No additional notes."
                                    : prescription.Notes);
                        });

                        // Medicines
                        col.Item().Text("Medicines")
                            .FontSize(18)
                            .Bold();

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Blue.Medium).Padding(8)
                                    .Text("Medicine")
                                    .Bold()
                                    .FontColor(Colors.White);

                                header.Cell().Background(Colors.Blue.Medium).Padding(8)
                                    .Text("Dosage")
                                    .Bold()
                                    .FontColor(Colors.White);

                                header.Cell().Background(Colors.Blue.Medium).Padding(8)
                                    .Text("Frequency")
                                    .Bold()
                                    .FontColor(Colors.White);

                                header.Cell().Background(Colors.Blue.Medium).Padding(8)
                                    .Text("Duration")
                                    .Bold()
                                    .FontColor(Colors.White);
                            });

                            foreach (var medicine in prescription.Medicines)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(medicine.MedicineName);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(medicine.Dosage);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(medicine.Frequency);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(medicine.Duration);
                            }
                        });

                        // Signature
                        col.Item().PaddingTop(30).AlignRight().Column(sign =>
                        {
                            sign.Item().Text("_____________________");
                            sign.Item().Text("Doctor Signature").Bold();
                        });

                        // Note
                        col.Item()
                            .PaddingTop(20)
                            .AlignCenter()
                            .Text("Wishing you a speedy recovery ❤️")
                            .Italic()
                            .FontColor(Colors.Green.Darken2);
                    });

                    // Footer
                    page.Footer()
                        .BorderTop(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .PaddingTop(10)
                        .Row(row =>
                        {
                            row.RelativeItem()
                                .Text("Generated by Healthcare Management System")
                                .FontSize(10);

                            row.ConstantItem(150)
                                .AlignRight()
                                .Text($"Generated: {DateTime.Now:dd MMM yyyy hh:mm tt}")
                                .FontSize(10);
                        });
                });
            }).GeneratePdf();
        }

        public async Task<Result<string>> UpdatePrescription(PrescriptionUpdateRequest model)
        {
            var userId = httpContextService.GetUserId();

            // Get current doctor
            var doctor = await doctorRepository
                .FirstOrDefaultAsync(x => x.UserId == userId
                 );

            if (doctor is null)
                return Result<string>.Failure("Doctor not found", 404);

            // Get prescription
            var prescription = await prescriptionRepository
                .FirstOrDefaultAsync(x => x.Id == model.PrescriptionId);

            if (prescription is null)
                return Result<string>.Failure("Prescription not found", 404);

            // Get appointment
            var appointment = await appointmentRepository
                .FirstOrDefaultAsync(x => x.Id == prescription.AppointmentId);

            if (appointment is null)
                return Result<string>.Failure("Appointment not found", 404);

            // Check doctor owns this appointment
            if (appointment.DoctorId != doctor.Id)
                return Result<string>.Failure("Unauthorized access", 403);

            // Update prescription details
            prescription.Diagnosis = model.Diagnosis;
            prescription.Notes = model.Notes;

            await prescriptionRepository.UpdateAsync(prescription);

            // Delete old medicines
            await prescriptionItemRepository.DeleteByPrescriptionId(prescription.Id);

            // Add new medicines
            foreach (var medicine in model.Medicines)
            {
                await prescriptionItemRepository.AddAsync(new PrescriptionItem
                {
                    PrescriptionId = prescription.Id,
                    MedicineName = medicine.MedicineName,
                    Dosage = medicine.Dosage,
                    Frequency = medicine.Frequency,
                    Duration = medicine.Duration
                });
            }

            // Save all changes
            await unitOfWork.SaveChangesAsync();
            var patient = await patientRepository.GetByIdAsync(appointment.PatientId);
            var user = await authRepository.GetByIdAsync(doctor.UserId);

            if (patient is null)
            {
                return Result<string>.Failure("Patient not found", 404);
            }

            await notificationService.SendNotification(
                patient.UserId.ToString(),
                $@"💊 Your prescription has been updated by the Doctor {user.FullName}"
            );

            return Result<string>.Success(
                "Prescription updated successfully",
                200);
        }

        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionForDoctor(Guid id)
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
            {
                return Result<PatientPrescriptionFullDetailResponse>
                    .Failure("Doctor not found", 404);
            }

            var prescription =
                await prescriptionRepository
                    .GetPrescriptionForDoctor(
                        id,
                        doctor.Id);

            if (prescription is null)
            {
                return Result<PatientPrescriptionFullDetailResponse>
                    .Failure("Prescription not found", 404);
            }

            var medicines =
                await prescriptionItemRepository
                    .GetPrescriptionItems(id);

            prescription.Medicines = medicines.ToList();

            return Result<PatientPrescriptionFullDetailResponse>
                .Success(
                    prescription,
                    "Prescription fetched successfully",
                    200);
        }
    }

}


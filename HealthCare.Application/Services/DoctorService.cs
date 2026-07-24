using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.AppEncryption;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IStorageServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using QuestPDF.Helpers;

namespace HealthCare.Application.Services
{
    public class DoctorService(IDoctorRepository doctorRepository,IMapper mapper,IAuthRepository authRepository,IUnitOfWork unitOfWork,IAppEncryption appEncryption,IHttpContextService httpContextService,IAppointmentRepository appointmentRepository,INotificationService notificationService,IStorageService storageService,IAppFileRepository appFileRepository,IPatientRepository patientRepository,IPrescriptionRepository prescriptionRepository,IPrescriptionItemRepository prescriptionItemRepository,ICacheService cacheService) : IDoctorService
    {
        private const string DoctorCacheKey= "doctors";
        public async Task<Result<DoctorResponse>> AddDoctor(DoctorRequest model)
        {
            using var transaction = unitOfWork.BeginTransaction();

            var user = mapper.Map<User>(model);
            var isExists = await authRepository.FirstOrDefaultAsync(x => x.Email == model.Email);
            if(isExists is null)
            {
                user.UserRole = Domain.Enums.UserRole.Doctor;
                user.Email = model.Email;
                user.Salt = appEncryption.GenerateSalt();
                user.PasswordHash = appEncryption.HashPassword(model.Password, user.Salt);
                await authRepository.AddAsync(user);

                var doctor = mapper.Map<Doctor>(model);
                doctor.UserId = user.Id;

                await doctorRepository.AddAsync(doctor);

                if (model.file is not null)
                {

                    if (model.file.Length > 3 * 1024 * 1024)
                    {
                        return Result<DoctorResponse>.Failure(
                            "File size cannot exceed 3 MB",
                            400);
                    }


                    var allowedTypes = new[]
                    {
            "image/jpeg",
            "image/png"
        };

                    if (!allowedTypes.Contains(model.file.ContentType))
                    {
                        return Result<DoctorResponse>.Failure(
                            "Only JPG and PNG images are allowed",
                            400);
                    }

                    AppFile appFile = new();

                    (appFile.FilePath, appFile.FileName)
                        = await storageService.SaveFile(model.file);

                    appFile.EntityId = doctor.Id;
                    appFile.AppModule = Domain.Enums.AppModule.Doctor;
                    appFile.FileType = model.file.ContentType;

                    await appFileRepository.AddAsync(appFile);
                }

                var returnVal = await unitOfWork.SaveChangesAsync();
                if (returnVal > 0)
                {
                    transaction.Commit();
                    await cacheService.RemoveAsync(DoctorCacheKey);
                    var response = mapper.Map<DoctorResponse>(doctor);
                    response.FullName = user.FullName;
                    response.Email = user.Email;
                    return Result<DoctorResponse>.Success(response, "Doctor Created Successfully", 201);
                }
                transaction.Rollback();
                return Result<DoctorResponse>.Failure("Their is an error in making your request please try again later", 400);
            }
            return Result<DoctorResponse>.Failure("Account Already Exists", 400);
        }

        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctors()
        {
            var doctors = await doctorRepository.GetAllDoctors();
            if(doctors is not null)
            {
                return Result<IEnumerable<DoctorCardResponse>>.Success(doctors, "Doctors Fetched Successfully", 200);
            }
            return Result<IEnumerable<DoctorCardResponse>>.Failure("No data Found try again later...", 400);
        }

        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctorsForPagination(int pageNo, int pageSize)
        {
            var cacheKey = $"doctors_page_{pageNo}_{pageSize}";

            var cacheResponse = await cacheService.GetAsync<IEnumerable<DoctorCardResponse>>(cacheKey);

            if (cacheResponse is not null)
            {
                return Result<IEnumerable<DoctorCardResponse>>.Success(
                    cacheResponse,
                    "Doctors fetched from cache",
                    200);
            }

            var doctors = await doctorRepository.GetAllDoctorsForPagination(pageNo, pageSize);

            if (doctors is null || !doctors.Any())
            {
                return Result<IEnumerable<DoctorCardResponse>>.Failure(
                    "No records found to show",
                    400);
            }

            await cacheService.SetAsync(
                cacheKey,
                doctors,
                TimeSpan.FromMinutes(5));

            return Result<IEnumerable<DoctorCardResponse>>.Success(
                doctors,
                "Doctors fetched successfully",
                200);
        }

        public async Task<Result<IEnumerable<DoctorAppointmentResponse>>> GetDoctorAppointments()
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<IEnumerable<DoctorAppointmentResponse>>
                    .Failure("Doctor not found", 404);

            var myAppointments = await doctorRepository.GetDoctorAppointments(doctor.Id);

            return Result<IEnumerable<DoctorAppointmentResponse>>
                .Success(myAppointments, "Doctor Appointments Fetched", 200);
        }

        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsByName(string name)
        {
            var doctors = await doctorRepository.GetDoctorsByName(name);
            if(doctors is not null)
            {
                return Result<IEnumerable<DoctorCardResponse>>.Success(doctors, "Doctors By Name Fetched Successfully", 200);
            }
            return Result<IEnumerable<DoctorCardResponse>>
             .Failure("Doctors fetched failed", 500);
        }

        public async  Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsBySpecialization(string specialization)
        {
            var cacheResponse = await cacheService.GetAsync<IEnumerable<DoctorCardResponse>>(DoctorCacheKey);
            if(cacheResponse is not null)
            {
                return Result<IEnumerable<DoctorCardResponse>>.Success(cacheResponse, "Doctors with Specialization fetched", 200);
            }
            var doctors = await doctorRepository.GetDoctorsBySpecialization(specialization);
            await cacheService.SetAsync(DoctorCacheKey, doctors, TimeSpan.FromMinutes(30));
            if(doctors is not null)
            {

                return Result<IEnumerable<DoctorCardResponse>>
              .Success(doctors, "Doctors fetched successfully", 200);

            }

            return Result<IEnumerable<DoctorCardResponse>>
              .Failure("Doctors fetched failed", 500);


        }

        public async Task<Result<DoctorResponse>> GetMyDoctorProfile()
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository.GetDoctors(userId);

            if (doctor is null)
                return Result<DoctorResponse>.Failure("Doctor not found", 404);

            return Result<DoctorResponse>.Success(
                doctor,
                "Profile fetched successfully",
                200);
        }

        public async Task<Result<IEnumerable<string>>> GetpecializationOfDoctors()
        {
            var doctors = await doctorRepository.GetSpecializations();
            if(doctors is not null)
            {
                return Result<IEnumerable<string>>.Success(doctors, "Specializations Fetched Successfully", 200);
            }
            return Result<IEnumerable<string>>.Failure("Error in fetching details please try again later...",500);
        }

        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionByAppointment(Guid id)
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository
    .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<PatientPrescriptionFullDetailResponse>.Failure("Doctor not found");

            var prescription = await prescriptionRepository
                .GetDoctorPrescriptionByAppointment(id, doctor.Id);

            if (prescription is null)
                return Result<PatientPrescriptionFullDetailResponse>.Failure("Prescription not found");

            var medicines = await prescriptionItemRepository
                .GetPrescriptionItems(prescription.Id);

            prescription.Medicines = medicines.ToList();


            return Result<PatientPrescriptionFullDetailResponse>
                .Success(
                    prescription,
                    "Prescription fetched successfully",
                    200);
        }

        public async Task<Result<string>> UpdateAppointment(DoctorAppointmentUpdateStatus model)
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<string>.Failure("Doctor not found", 404);

            var appointment = await appointmentRepository
                .FirstOrDefaultAsync(x => x.Id == model.AppointmentId);

            if (appointment is null)
                return Result<string>.Failure("Appointment not found", 404);

            if (appointment.DoctorId != doctor.Id)
                return Result<string>.Failure("Unauthorized access", 403);

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.Id == appointment.PatientId);

            if (patient is null)
                return Result<string>.Failure("Patient not found", 404);

            appointment.Status = model.Status;

            await appointmentRepository.UpdateAsync(appointment);
            await unitOfWork.SaveChangesAsync();
            var user = await authRepository.GetByIdAsync(doctor.UserId);

            await notificationService.SendNotification(
                patient.UserId.ToString(),
                $"Your appointment has been {model.Status} by Dr {user.FullName}"
            );

            return Result<string>.Success("Status updated successfully", 200);
        }

        public async Task<Result<DoctorResponse>> UpdateDoctorProfile(DoctorUpdateRequest model)
        {
            var userId = httpContextService.GetUserId();

            var doctor = await doctorRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            var user = await authRepository.GetByIdAsync(userId);

            doctor.ContactNumber = model.ContactNumber;
            doctor.Specialization = model.Specialization;
            doctor.ExperienceYears = model.ExperienceYears;
            doctor.ConsultationFee = model.ConsultationFee;

            user.FullName = model.FullName;

            await doctorRepository.UpdateAsync(doctor);
            await authRepository.UpdateAsync(user);

           var returnVal= await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                var response=mapper.Map<DoctorResponse>(doctor);
                response.FullName = user.FullName;
                response.Email = user.Email;
                return Result<DoctorResponse>.Success(response, "Your Profile is Updated", 200);
            }
            return Result<DoctorResponse>.Failure("Their is an error please try again later",500);
        }
    }
}

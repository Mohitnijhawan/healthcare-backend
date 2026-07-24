using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.Services
{
    public class AppointmentService(IAppointmentRepository appointmentRepository,IUnitOfWork unitOfWork,IDoctorRepository doctorRepository,IMapper mapper,IPatientRepository patientRepository,IHttpContextService httpContextService,INotificationService notificationService,IAuthRepository authRepository,ICacheService cacheService) : IAppointmentService
    {
        private const string AppointmentCacheKey = "appointment";
        public async Task<Result<AppointmentResponse>> BookAppointment(AppointmentRequest model)
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (patient is null)
            {
                return Result<AppointmentResponse>.Failure(
                    "Patient profile not found",
                    404);
            }

            var doctor = await doctorRepository
                .GetByIdAsync(model.DoctorId);

            if (doctor is null)
            {
                return Result<AppointmentResponse>.Failure(
                    "Doctor not found",
                    404);
            }

            var appointment = mapper.Map<Appointment>(model);

            appointment.PatientId = patient.Id;
            appointment.DoctorId = doctor.Id;
            appointment.Status = AppointmentStatus.Pending;

            await appointmentRepository.AddAsync(appointment);

            var returnVal = await unitOfWork.SaveChangesAsync();
            var user = await authRepository.GetByIdAsync(patient.UserId);
            await notificationService.SendNotification(doctor.UserId.ToString(), $@"You have an Appointment by {user.FullName}");


            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(AppointmentCacheKey);
                var response = mapper.Map<AppointmentResponse>(appointment);

                return Result<AppointmentResponse>.Success(
                    response,
                    "Appointment booked successfully",
                    201);
            }

            return Result<AppointmentResponse>.Failure(
                "There is an error please try again later",
                500);
        }

        public async Task<Result<IEnumerable<PatientAppointmentResponse>>> GetMyAppointments()
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (patient is null)
            {
                return Result<IEnumerable<PatientAppointmentResponse>>
                    .Failure("Patient profile not found", 404);
            }

            var appointments = await appointmentRepository
                .GetPatientAppointments(patient.Id);

            return Result<IEnumerable<PatientAppointmentResponse>>
                .Success(appointments, "Your Appointments Detail", 200);
        }
    }
}

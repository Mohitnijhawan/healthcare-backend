using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IDoctorService
    {
        Task<Result<DoctorResponse>> AddDoctor(DoctorRequest model);
        Task<Result<DoctorResponse>> GetMyDoctorProfile();
        Task<Result<IEnumerable<DoctorAppointmentResponse>>> GetDoctorAppointments();
        Task<Result<string>> UpdateAppointment(DoctorAppointmentUpdateStatus model);
        Task<Result<DoctorResponse>> UpdateDoctorProfile(DoctorUpdateRequest model);
        Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctors();
        Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctorsForPagination(int pageNo,int pageSize);
        Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionByAppointment(Guid id);
        Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsBySpecialization(string specialization);
        Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsByName(string name);
        Task<Result<IEnumerable<string>>> GetpecializationOfDoctors();
    }
}

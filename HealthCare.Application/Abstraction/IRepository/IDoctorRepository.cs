using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IDoctorRepository:IBaseRepository<Doctor>
    {
        Task<DoctorResponse> GetDoctors(Guid userId);

        Task<IEnumerable<DoctorAppointmentResponse>> GetDoctorAppointments(Guid id);

        Task<IEnumerable<DoctorCardResponse>> GetAllDoctors();
        Task<IEnumerable<DoctorCardResponse>> GetAllDoctorsForPagination(int pageNo,int pageSize);
        Task<IEnumerable<DoctorCardResponse>> GetDoctorsBySpecialization(string specialization);
        Task<IEnumerable<DoctorCardResponse>> GetDoctorsByName(string name);

        Task<IEnumerable<string>> GetSpecializations();

        Task<Doctor?> GetByUserIdAsync(Guid userId);




    }
}

using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IPatientRepository:IBaseRepository<Patient>
    {
        Task<PatientResponse> GetMyProfile(Guid userId);

        Task<IEnumerable<PatientResponse>> GetPatients();

        Task<Patient?> GetByUserIdAsync(Guid userId);
    }
}

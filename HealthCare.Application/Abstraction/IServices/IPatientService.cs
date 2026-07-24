using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IPatientService
    {
        Task<Result<PatientResponse>> AddPatient(PatientRequest model);

        Task<Result<PatientResponse>> GetMyProfile();

        Task<Result<PatientResponse>> UpdatePatientProfile(PatientUpdateRequest model);


    }
}

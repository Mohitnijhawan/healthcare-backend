using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.AI;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IAIService
    {
        Task<Result<SymptomResponse>> GetSymptomSuggestion(SymptomRequest model);

        Task<Result<string>> ExplainPrescriptionAsync(PatientPrescriptionFullDetailResponse prescription);
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IPrescriptionService
    {
        Task<Result<PrescriptionResponse>> CreatePrescription(PrescriptionRequest model);

        Task<Result<IEnumerable<PatientPrescriptionResponse>>> GetPatientPrescriptions();

        Task<byte[]> DownloadPrescription(Guid id);

        Task<Result<PatientPrescriptionFullDetailResponse>>
    GetPatientPrescriptionById(Guid id);

        Task<Result<string>> UpdatePrescription(PrescriptionUpdateRequest model);

        Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionForDoctor(Guid id);

    }
}

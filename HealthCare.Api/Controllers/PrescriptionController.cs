using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController(IPrescriptionService prescriptionService) : ControllerBase
    {
        [Authorize]
        [HttpPost("create-prescription")]
        public async Task<Result<PrescriptionResponse>> CreatePrescription(PrescriptionRequest model)
        {
            return await prescriptionService.CreatePrescription(model);
        }

        [Authorize]
        [HttpGet("get-patient-prescription")]
        public async Task<Result<IEnumerable<PatientPrescriptionResponse>>> GetPatientPrescriptions()
        {
            return await prescriptionService.GetPatientPrescriptions();
        }

        [Authorize]
        [HttpGet("get-full-prescription-details/{id:guid}")]
        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPatientPrescriptionById(Guid id)
        {
            return await prescriptionService.GetPatientPrescriptionById(id);
        }

        [Authorize]
        [HttpGet("download-prescription/{id}")]
        public async Task<IActionResult> DownloadPrescription(Guid id)
        {
            var pdfBytes =
                await prescriptionService
                    .DownloadPrescription(id);

            return File(
                pdfBytes,
                "application/pdf",
                $"Prescription-{id}.pdf");
        }

        [Authorize]
        [HttpPut("update-prescription")]
        public async Task<Result<string>> UpdatePrescription(PrescriptionUpdateRequest model)
        {
            return await prescriptionService.UpdatePrescription(model);
        }


        [Authorize]
        [HttpGet("prescription-by-id/{id:guid}")]
        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionForDoctor(Guid id)
        {
            return await prescriptionService.GetPrescriptionForDoctor(id);
        }
    }
}

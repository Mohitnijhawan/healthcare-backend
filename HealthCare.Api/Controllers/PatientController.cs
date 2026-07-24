using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController(IPatientService patientService) : ControllerBase
    {
        [Authorize]
        [HttpPost("create-patient")]
        public async Task<Result<PatientResponse>> AddPatient([FromForm] PatientRequest model)
        {
            return await patientService.AddPatient(model);
        }

        [Authorize]
        [HttpGet("patient-profile")]
        public async Task<Result<PatientResponse>> GetMyProfile()
        {
            return await patientService.GetMyProfile();
        }

        [Authorize]
        [HttpPut("update-patient-profile")]
        public async Task<Result<PatientResponse>> UpdatePatient(PatientUpdateRequest model)
        {
            return await patientService.UpdatePatientProfile(model);
        }


      

    }
}

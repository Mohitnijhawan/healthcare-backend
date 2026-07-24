using AutoMapper;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.AI;
using HealthCare.Application.Services;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController(IAIService aIService,IPrescriptionService prescriptionService) : ControllerBase
    {
        [Authorize]
        [HttpPost("symptom-suggestion")]
        public async Task<Result<SymptomResponse>> GetSymptomSuggestion([FromBody] SymptomRequest model)
        {
            return await aIService.GetSymptomSuggestion(model);

        }

        [Authorize]
        [HttpGet("explain-prescription/{id:guid}")]
        public async Task<Result<string>> ExplainPrescription(Guid id)
        {
            var prescription = await prescriptionService.GetPatientPrescriptionById(id);
            if(prescription is null)
            {
                return Result<string>.Failure("No prescription founded to explain");
            }
            return  await aIService.ExplainPrescriptionAsync(prescription.Data!);
           
        }
    }
}

using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.ServicesProvide;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesProvideController(IServicesProvideService servicesProvide) : ControllerBase
    {
        [Authorize]
        [HttpPost("add-service")]
        public async Task<Result<ServicesProvideResponse>> AddService(ServicesProvideRequest model)
        {
            return await servicesProvide.AddService(model);
        }

        [HttpGet("get-services")]
        public async Task<Result<IEnumerable<ServicesProvideResponse>>> GetAllServices()
        {
            return await servicesProvide.GetAllServices();
        }

        [Authorize]
        [HttpGet("get-service/{id:guid}")]
        public async Task<Result<ServicesProvideResponse>> GetServiceById(Guid id)
        {
            return await servicesProvide.GetServiceById(id);
        }

        [Authorize]
        [HttpPut("update-service")]
        public async Task<Result<ServicesProvideResponse>> UpdateService(ServicesProvideUpdateRequest model)
        {
            return await servicesProvide.UpdateService(model);
        }

        [Authorize]
        [HttpDelete("delete/{id:guid}")]
        public async Task<Result<ServicesProvideResponse>> DeleteContact(Guid id)
        {
            return await servicesProvide.DeleteContact(id);
        }
    }

}

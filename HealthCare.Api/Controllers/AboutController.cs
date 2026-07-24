using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController(IAboutService aboutService) : ControllerBase
    {
        [HttpGet("get-abouts")]
        public async Task<Result<IEnumerable<AboutResponse>>> GetAbouts()
        {
            return await aboutService.GetAbouts();
        }

        [Authorize]
        [HttpPost("add-about")]
        public async Task<Result<AboutResponse>> AddAbout(AboutRequest model)
        {
            return await aboutService.AddAbout(model);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<Result<AboutResponse>> GetAboutById(Guid id)
        {
            return await aboutService.GetAboutById(id);
        }

        [Authorize]
        [HttpPut("update-about")]
        public async Task<Result<AboutResponse>> UpdateAbout(AboutUpdateRequest model)
        {
            return await aboutService.UpdateAbout(model);
        }

        [Authorize]
        [HttpDelete("delete/{id:guid}")]
        public async Task<Result<AboutResponse>> DeleteAbout(Guid id)
        {
            return await aboutService.DeleteAbout(id);
        }



    }
}

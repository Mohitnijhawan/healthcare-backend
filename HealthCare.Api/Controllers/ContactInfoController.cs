using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.ContactInfo;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactInfoController(IContactInfoService contactInfoService) : ControllerBase
    {
        [Authorize]
        [HttpPost("add-contactinfo")]
        public async Task<Result<ContactInfoResponse>> AddContact(ContactInfoRequest model)
        {
            return await contactInfoService.AddContact(model);
        }


        [HttpGet("get-all-contactinfos")]
        public async Task<Result<IEnumerable<ContactInfoResponse>>> GetAllContactInfo()
        {
            return await contactInfoService.GetAllContactInfo();
        }

        [Authorize]
        [HttpGet("get-contactinfo/{id:guid}")]
        public async Task<Result<ContactInfoResponse>> GetContactInfoById(Guid id)
        {
            return await contactInfoService.GetContactInfoById(id);
        }

        [Authorize]
        [HttpPut("update-contactinfo")]
        public async Task<Result<ContactInfoResponse>> UpdateContactInfo(ContactUpdateRequest model)
        {
            return await contactInfoService.UpdateContactInfo(model);
        }

        [Authorize]
        [HttpDelete("delete/{id:guid}")]
        public async Task<Result<ContactInfoResponse>> DeleteContactInfo(Guid id)
        {
            return await contactInfoService.DeleteContactInfo(id);
        }
    }
}

using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Contact;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController(IContactService contactService) : ControllerBase
    {
        
        [HttpPost("create-contact")]
        public async Task<Result<ContactResponse>> AddContact(ContactRequest model)
        {
            return await contactService.AddContact(model);
        }

        [Authorize]
        [HttpGet("get-contacts")]
        public async Task<Result<IEnumerable<ContactResponse>>> GetAllContacts()
        {
            return await contactService.GetAllContacts();
        }

        [Authorize]
        [HttpGet("get-contact/{id:guid}")]
        public async Task<Result<ContactResponse>> GetContactById(Guid id)
        {
            return await contactService.GetContactById(id);
        }

        [Authorize]
        [HttpDelete("delete-contact/{id:guid}")]
        public async Task<Result<ContactResponse>> DeleteContact(Guid id)
        {
            return await contactService.DeleteContact(id);
        }

        [Authorize]
        [HttpPut("update-reply")]
        public async Task<Result<string>> ReplyAsync(ContactReplyRequest request)
        {
            return await contactService.ReplyAsync(request);
        }

    }
}

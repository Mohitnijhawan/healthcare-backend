using HealthCare.Application.Abstraction.IEmailService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController(IEmailService emailService) : ControllerBase
    {

        [HttpPost("test")]
        public async Task<IActionResult> TestEmail()
        {
            await emailService.SendEmailAsync(new EmailRequest
            {
                To = "mohitnijhawan79@gmail.com",
                Subject = "HealthCare Email Test",
                Body = @"
                <h2>🎉 Congratulations</h2>
                <p>Email Integration is working successfully.</p>
            "
            });

            return Ok("Email Sent Successfully");
        }
    }
}

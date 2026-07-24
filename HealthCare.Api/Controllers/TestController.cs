using HealthCare.Api.Hubs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IHubContext<NotificationHub> _hub;

        public TestController(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send()
        {
            await _hub.Clients.All.SendAsync("ReceiveMessage", "SignalR working!");
            return Ok("sent");
        }
    }
}

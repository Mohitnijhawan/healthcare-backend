using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatMessageController(IChatMessageService chatMessageService) : ControllerBase
    {
        [Authorize]
        [HttpPost("send-message")]
        public async Task<Result<ChatMessageResponse>> SendMessage(ChatMessageRequest model)
        {
            return await chatMessageService.SendMessage(model);

        }


        [HttpPut("mark-read/{appointmentId}")]
        public async Task<Result<string>> MarkAsRead(Guid appointmentId)
        {
            return await chatMessageService.MarkMessageAsRead(appointmentId);
        }

        [Authorize]
        [HttpGet("messages/{appointmentId:guid}")]
        public async Task<Result<IEnumerable<ChatMessageResponse>>> GetMessages(Guid appointmentId)
        {
            return await chatMessageService.GetMessages(appointmentId);
         }


        [Authorize]
        [HttpPut("clear-chat/{appointmentId}")]
        public async Task<Result<string>> ClearChat(Guid appointmentId)
        {
            return await chatMessageService.ClearChat(appointmentId);
        }
    }
}

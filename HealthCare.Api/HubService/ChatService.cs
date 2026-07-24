using HealthCare.Api.Hubs;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.ChatMessage;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.HubService
{
    public class ChatService : IChatService
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatService(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task MessageSeenAsync(Guid senderUserId, Guid appointmentId)
        {
            await _hubContext.Clients.All.SendAsync("MessageSeen", appointmentId);
        }

        public async Task SendMessageAsync(Guid receiverUserId, ChatMessageResponse message)
        {
            Console.WriteLine("SignalR SendMessageAsync Called");

            await _hubContext.Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}

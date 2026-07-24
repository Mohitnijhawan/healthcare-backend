using HealthCare.Api.Hubs;
using HealthCare.Application.Abstraction.IServices;
using Microsoft.AspNetCore.SignalR;

namespace HealthCare.Api.HubService
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationService(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }
        public async Task SendNotification(string userId, string message)
        {
            Console.WriteLine("Before SendAsync");

            await _hub.Clients.All.SendAsync("ReceiveNotification",message);

            Console.WriteLine("After SendAsync");
        }
    }
}

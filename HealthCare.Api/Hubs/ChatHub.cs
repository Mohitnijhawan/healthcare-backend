using Microsoft.AspNetCore.SignalR;

namespace HealthCare.Api.Hubs
{
    public class ChatHub:Hub
    {
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"Connected User: {Context.UserIdentifier}");

            await base.OnConnectedAsync();
        }
    }
}

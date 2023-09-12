using Microsoft.AspNetCore.SignalR;

namespace BHW.Server.SignalR
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string message)
        {
            await Clients.All.SendAsync("RecivedMessage", message);
        }
    }
}

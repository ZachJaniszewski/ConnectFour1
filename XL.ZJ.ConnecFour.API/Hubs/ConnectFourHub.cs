using Microsoft.AspNetCore.SignalR;

namespace XL.ZJ.ConnectFour.API.Hubs;

public class ConnectFourHub : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}

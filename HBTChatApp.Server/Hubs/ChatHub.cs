
using Microsoft.AspNetCore.SignalR;

namespace HBTChatApp.Server.Hubs;

public class ChatHub : Hub
{
    public async Task JoinUser(int userId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"user_{userId}"
        );
    }
}

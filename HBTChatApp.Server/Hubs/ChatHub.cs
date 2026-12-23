using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace HBTChatApp.Server.Hubs;

public class ChatHub : Hub
{
    #region Fields

    private static readonly ConcurrentDictionary<int, int> OnlineUsers = new();
    private static readonly ConcurrentDictionary<string, int> UserConnections = new();

    #endregion

    #region Hub Methods

    public async Task JoinUser(int userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

        if (UserConnections.TryAdd(Context.ConnectionId, userId))
        {
            int count = OnlineUsers.AddOrUpdate(userId, 1, (_, current) => current + 1);

            if (count == 1)
                await Clients.All.SendAsync("UserStatusChanged", userId, true);
        }
    }

    public List<int> GetOnlineUsers()
    {
        return OnlineUsers.Keys.ToList();
    }

    #endregion

    #region Disconnect
    
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (UserConnections.TryRemove(Context.ConnectionId, out int userId))
        {
            if (OnlineUsers.TryGetValue(userId, out int count))
            {
                if (count <= 1)
                {
                    OnlineUsers.TryRemove(userId, out _);

                    await Clients.All.SendAsync("UserStatusChanged", userId, false);
                }
                else
                {
                    OnlineUsers.TryUpdate(userId, count - 1, count);
                }
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    #endregion
}
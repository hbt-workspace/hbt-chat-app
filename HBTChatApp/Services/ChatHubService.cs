using HBTChatApp.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace HBTChatApp.Services;

public class ChatHubService : IAsyncDisposable
{
    #region Fields and Constructor

    private readonly HubConnection _connection;
    public event Action<ChatMessageModel>? MessageReceived;
    public event Action<int, bool>? UserStatusChanged;
    public HashSet<int> OnlineUsers { get; } = new();
    private int _userId;                                            // NEW
    public string LastError { get; private set; } = "";             // NEW
    public string Status => $"{_connection.State} | user {_userId} | {_hubUrl} {LastError}";   // NEW
    private readonly string _hubUrl;

    public ChatHubService(HttpClient httpClient)
    {
        var hubUrl = new Uri(httpClient.BaseAddress!, "hubs/chat");
        _hubUrl = hubUrl.ToString();

        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<ChatMessageModel>("ReceiveMessage", message =>
            {
                MessageReceived?.Invoke(message);
            }
        );

        // NEW: join the group again after a reconnect
        _connection.Reconnected += async _ =>
        {
            if (_userId != 0)
                await _connection.InvokeAsync("JoinUser", _userId);
        };

        _connection.On<int, bool>("UserStatusChanged", (userId, isOnline) =>
        {
            if (isOnline)
            {
                OnlineUsers.Add(userId);
            }
            else
            {
                OnlineUsers.Remove(userId);
            }
        UserStatusChanged?.Invoke(userId, isOnline);
        });
    }

    #endregion

    #region Connect

    public async Task ConnectAsync(int userId)
    {
        _userId = userId;
        try
        {
            if (_connection.State == HubConnectionState.Disconnected)
            {
                await _connection.StartAsync();
            }
            await _connection.InvokeAsync("JoinUser", userId);
            LastError = "";
        }
        catch (Exception ex)
        {
            LastError = ex.Message;                                 // NEW: keep the error
            throw;
        }
    }

    public async Task<List<int>> GetOnlineUsersAsync()
    {
        return await _connection.InvokeAsync<List<int>>("GetOnlineUsers");
    }
    
    #endregion

    #region Dispose

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    #endregion
}

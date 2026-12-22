using HBTChatApp.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace HBTChatApp.Services;
public class ChatHubService : IAsyncDisposable
{
    #region Fields and Constructor

    private readonly HubConnection _connection;
    public event Action<ChatMessageModel>? MessageReceived;

    public ChatHubService(HttpClient httpClient)
    {
        var hubUrl = new Uri(httpClient.BaseAddress!,"hubs/chat");

        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<ChatMessageModel>("ReceiveMessage",message =>
            {
                MessageReceived?.Invoke(message);
            }
        );
    }

    #endregion

    #region Connect

    public async Task ConnectAsync(int userId)
    {
        if (_connection.State == HubConnectionState.Disconnected)
        {
            await _connection.StartAsync();
        }
        await _connection.InvokeAsync("JoinUser", userId);
    }

    #endregion

    #region Dispose

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    #endregion
}

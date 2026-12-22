using HBTChatApp.Models;
using System.Net.Http.Json;

namespace HBTChatApp.Services;

public class ChatService
{
    #region Field and Constructor

    private readonly HttpClient _httpClient;

    public ChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    #endregion

    #region Send Message

    public async Task<ChatMessageModel> SendMessageAsync(SendMessageRequestModel request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/messages/send", request);

        response.EnsureSuccessStatusCode();

        var message = await response.Content.ReadFromJsonAsync<ChatMessageModel>();

        return message ?? throw new Exception("Unable to send message.");
    }

    #endregion

    #region Get conversation history

    public async Task<List<ChatMessageModel>> GetConversationAsync(int currentUserId, int otherUserId)
    {
        var messages = await _httpClient.GetFromJsonAsync<List<ChatMessageModel>>
                ($"api/messages?currentUserId={currentUserId}&otherUserId={otherUserId}");

        return messages ?? new List<ChatMessageModel>();
    }

    #endregion
}
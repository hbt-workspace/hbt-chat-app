using HBTChatApp.Models;
using System.Net.Http.Json;

namespace HBTChatApp.Services;

public class ChatService
{
    private readonly HttpClient _httpClient;

    public ChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Send a text message
    public async Task<ChatMessageModel> SendMessageAsync(SendMessageRequestModel request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/messages/send", request);

        response.EnsureSuccessStatusCode();

        var message = await response.Content.ReadFromJsonAsync<ChatMessageModel>();

        return message ?? throw new Exception("Unable to send message.");
    }

    // Get conversation history
    public async Task<List<ChatMessageModel>> GetConversationAsync(int currentUserId, int otherUserId)
    {
        var messages = await _httpClient.GetFromJsonAsync<
            List<ChatMessageModel>>($"api/messages?currentUserId={currentUserId}&otherUserId={otherUserId}"
        );

        return messages ?? new List<ChatMessageModel>();
    }
}
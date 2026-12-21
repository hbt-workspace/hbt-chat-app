
namespace HBTChatApp.Server.DTOs;

public class SendMessageRequestDto
{
    public int SentBy { get; set; }
    public int SentTo { get; set; }
    public string Message { get; set; } = string.Empty;
}

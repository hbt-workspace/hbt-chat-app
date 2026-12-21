namespace HBTChatApp.Models;

public class SendMessageRequestModel
{
    public int SentBy { get; set; }
    public int SentTo { get; set; }
    public string Message { get; set; } = string.Empty;
}
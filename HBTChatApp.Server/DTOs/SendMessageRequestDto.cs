namespace HBTChatApp.Server.DTOs;

public class SendMessageRequestDto
{
    #region Model Properties

    public int SentBy { get; set; }
    public int SentTo { get; set; }
    public string Message { get; set; } = string.Empty;

    #endregion
}
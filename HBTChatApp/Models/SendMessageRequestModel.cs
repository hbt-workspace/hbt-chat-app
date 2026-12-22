namespace HBTChatApp.Models;

public class SendMessageRequestModel
{
    #region View Model Properties

    public int SentBy { get; set; }
    public int SentTo { get; set; }
    public string Message { get; set; } = string.Empty;

    #endregion
}
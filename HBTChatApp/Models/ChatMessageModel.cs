namespace HBTChatApp.Models;

public class ChatMessageModel
{
    #region View Model Properties

    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public int MessageType { get; set; }
    public int SentBy { get; set; }
    public int SentTO { get; set; }
    public DateTime CreatedOn { get; set; }

    #endregion 
}
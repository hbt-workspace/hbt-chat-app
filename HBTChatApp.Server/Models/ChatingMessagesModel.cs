namespace HBTChatApp.Server.Models

{
    public class ChatingMessagesModel : BaseModel
    {
        #region Data Model Properties

        public int Id { get; set; }
        public int MessageType { get; set; }
        public string Message { get; set; } = String.Empty;
        public int SentBy { get; set; }
        public int SentTO { get; set; }
        
        #endregion
    }
}
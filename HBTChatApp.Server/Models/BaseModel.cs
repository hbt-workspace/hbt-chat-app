namespace HBTChatApp.Server.Models
{
    public class BaseModel
    {
        #region Data Model Properties
        
        public bool IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        #endregion
    }
}
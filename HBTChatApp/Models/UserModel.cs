namespace HBTChatApp.Models
{
    public class UserModel : BaseModel
    {
        #region View Model Properties

        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
       
        #endregion
    }
}
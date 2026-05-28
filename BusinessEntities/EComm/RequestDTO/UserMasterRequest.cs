using BusinessEntities.Common;

namespace BusinessEntities.EComm.RequestDTO
{
    public class UserMasterRequest :BaseRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int UserTypeId { get; set; }
        public string? ImagePath { get; set; }
    }
}

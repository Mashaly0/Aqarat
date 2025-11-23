namespace Aqarat.Web.Models.Sessions
{
    public class AuthSessionModel
    {
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string AqaratUniqueId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; }
        public bool IsVerifiedByAbsher { get; set; }

    }

}

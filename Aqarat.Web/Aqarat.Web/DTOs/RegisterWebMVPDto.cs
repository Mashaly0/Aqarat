namespace Aqarat.Web.DTOs
{
    public class RegisterWebMVPDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string Password { get; set; } = null!;
        public string? InvitationCode { get; set; }
        public Guid? UserTypeId { get; set; }
    }

}

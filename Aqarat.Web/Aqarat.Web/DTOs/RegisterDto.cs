namespace Aqarat.Web.DTOs
{
    public class RegisterDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string Password { get; set; } = null!;
        public string? ReferrerAqaratUniqueId { get; set; }
        public Guid? UserTypeId { get; set; }
    }

}

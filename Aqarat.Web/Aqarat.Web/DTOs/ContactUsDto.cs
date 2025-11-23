namespace Aqarat.Web.DTOs
{
    public class ContactUsDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactPhoneNumber { get; set; }
        public byte MessageType { get; set; }
        public string MessageBody { get; set; }
        public string? UserId { get; set; }
    }

}

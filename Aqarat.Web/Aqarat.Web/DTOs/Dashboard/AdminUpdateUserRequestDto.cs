namespace Aqarat.Web.DTOs.Dashboard
{
    public class AdminUpdateUserRequestDto
    {
        public AdminUpdateUserDto User { get; set; }
        public List<UserCertificateDto> Certificates { get; set; }
    }
}

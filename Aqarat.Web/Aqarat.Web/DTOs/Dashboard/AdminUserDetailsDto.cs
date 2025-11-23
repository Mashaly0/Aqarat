using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Aqarat.Web.DTOs.Dashboard
{
    public class AdminUserDetailsDto
    {
        public AdminUpdateUserDto User { get; set; }
        [BindNever]
        public List<FALLicenseDto> AllLicenses { get; set; }

        public List<UserCertificateDto> UserCertificates { get; set; }

    }

    public class FALLicenseDto
    {
        public Guid? LicenseId { get; set; }
        public string? LicenseNameEn { get; set; }
        public string? LicenseNameAr { get; set; }
        public int? SortOrder { get; set; }
    }

    public class UserCertificateDto
    {
        public long? Id { get; set; }
        public string? UserId { get; set; }
        public Guid? LicenseId { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CertificatePhoto { get; set; }
        public bool? IsVerified { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }


}

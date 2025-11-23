using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class AdminUserDetailsDto
    {
        public AdminUpdateUserDto User { get; set; }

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

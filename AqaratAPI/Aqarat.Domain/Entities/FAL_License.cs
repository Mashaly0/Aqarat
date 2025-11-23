using System.ComponentModel.DataAnnotations;

namespace Aqarat.Domain.Entities
{
    public class FAL_License
    {
        [Key]
        public Guid LicenseId { get; set; } = Guid.NewGuid(); // 🔹 الحفاظ على التناسق مع User_FAL_Certificate

        [MaxLength(255)]
        public string? LicenseNameEn { get; set; } // 🔹 اسم الترخيص بالإنجليزية

        [MaxLength(255)]
        public string? LicenseNameAr { get; set; } // 🔹 اسم الترخيص بالعربية
        public int? SortOrder { get; set; } = 0;


        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<User_FAL_Certificate> UserCertificates { get; set; }
    }
}
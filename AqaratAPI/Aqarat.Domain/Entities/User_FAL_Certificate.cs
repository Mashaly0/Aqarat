using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Domain.Entities
{
    [Index(nameof(UserId))] // 🔹 تحسين سرعة البحث عند الاستعلام عن شهادات مستخدم
    [Index(nameof(LicenseId))] // 🔹 تحسين أداء البحث عن التراخيص
    public class User_FAL_Certificate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; } // 🔹 تحسين الأداء عبر Auto Increment

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; } // 🔹 جعل الحقل اختياريًا

        public Guid? LicenseId { get; set; } // 🔹 جعل الحقل اختياريًا

        [ForeignKey("LicenseId")]
        public FAL_License? License { get; set; } // 🔹 جعل الحقل اختياريًا

        [MaxLength(100)]
        public string? CertificateNumber { get; set; } // 🔹 جعل الحقل اختياريًا

        public string? CertificatePhoto { get; set; } // 🔹 جعل الحقل اختياريًا

        public bool IsVerified { get; set; } = false; // 🔹 التحقق الإداري من صحة الشهادة

        public bool IsDeleted { get; set; } = false; // 🔹 تفعيل Soft Delete

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        public void SetDeleted()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

        public void VerifyCertificate()
        {
            IsVerified = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
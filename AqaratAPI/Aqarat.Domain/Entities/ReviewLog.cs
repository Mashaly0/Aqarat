using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aqarat.Domain.Enums;

namespace Aqarat.Domain.Entities
{
    public class ReviewLog
    {
        [Key]
        public long Id { get; set; }

        public ReviewResourceType ResourceType { get; set; }

        /// <summary>خزننا كـ string لتوحيد الأنواع (Guid/long/...)</summary>
        [MaxLength(64)]
        public string ResourceId { get; set; } = default!;

        public ReviewDecision Decision { get; set; }

        [MaxLength(2000)]
        public string? Reason { get; set; }

        /// <summary>من قام بالمراجعة (أدمن). في Submitted يمكن أن يكون صاحب الطلب أو "system"</summary>
        public string ReviewerUserId { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>حقل مرن لتخزين أي بيانات إضافية مستقبلًا (JSON)</summary>
        public string? MetadataJson { get; set; }
    }

}

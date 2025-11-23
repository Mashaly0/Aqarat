using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyRequestResponse
    {
        public long Id { get; set; } // معرف الرد

        public long RequestId { get; set; }
        public PropertyRequest Request { get; set; }

        public string AgentId { get; set; } // الوسيط العقاري الذي قدم العرض
        public ApplicationUser Agent { get; set; }

        public decimal? ProposedPrice { get; set; } // السعر المقترح
        public string Message { get; set; } // تفاصيل العرض

        public byte Status { get; set; } = 0; // حالة العرض (0 = قيد المراجعة, 1 = مقبول, 2 = مرفوض)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

}

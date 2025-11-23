using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyRequestResponseDto
    {
        public long Id { get; set; }
        public long RequestId { get; set; }
        public string AgentId { get; set; }

        public string AgentName { get; set; }  // اسم الوسيط العقاري
        public string AgentPhoneNumber { get; set; } // رقم هاتف الوسيط العقاري

        public decimal? ProposedPrice { get; set; }
        public string Message { get; set; }

        public byte Status { get; set; } // 0 = قيد المراجعة, 1 = مقبول, 2 = مرفوض
        public DateTime CreatedAt { get; set; }
    }

}

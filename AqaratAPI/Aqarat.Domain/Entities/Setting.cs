using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class Setting
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Key { get; set; } // اسم الإعداد مثل "AdPricePerDay"
        public string Value { get; set; } // القيمة مثل "50"
        public string? Description { get; set; } // وصف الإعداد (اختياري)
        public string? DataType { get; set; } // مثال: "int", "decimal", "string"
        public string? Category { get; set; } // مثال: "Financial", "Ads", "General"
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

}

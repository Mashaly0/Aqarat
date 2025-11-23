using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }                      // Primary Key داخلي
        public string UserId { get; set; } = default!;     // معرف المستخدم الذي دفع
        public string PaymentGatewayId { get; set; } = default!; // الـ ID من Moyasar
        public string Status { get; set; } = default!;     // حالة الدفع (paid, failed, pending)
        public decimal Amount { get; set; } = 0;
        public string Currency { get; set; } = "SAR";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

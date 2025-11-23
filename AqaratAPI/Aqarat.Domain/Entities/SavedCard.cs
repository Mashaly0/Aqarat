using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class SavedCard
    {
        public Guid Id { get; set; }                    // المعرف الفريد للبطاقة (Primary Key)
        public string UserId { get; set; } = default!;   // معرف المستخدم الذي يملك البطاقة (علاقة مع المستخدم)
        public string TokenId { get; set; } = default!;  // رمز التوكن المأخوذ من Moyasar
        public string Brand { get; set; } = default!;    // نوع البطاقة: Visa, MasterCard, Mada, Amex
        public string Funding { get; set; } = default!;  // نوع البطاقة: Credit أو Debit
        public string Country { get; set; } = default!;  // الدولة التي أصدرت البطاقة
        public string LastFour { get; set; } = default!; // آخر ٤ أرقام من البطاقة
        public string ExpirationMonth { get; set; } = default!; // شهر الانتهاء (مثلاً "09")
        public string ExpirationYear { get; set; } = default!;  // سنة الانتهاء (مثلاً "27")
        public string CardholderName { get; set; } = default!;  // اسم حامل البطاقة
        public bool IsDefault { get; set; }                    // هل البطاقة الافتراضية؟
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // تاريخ إنشاء السجل
    }
}

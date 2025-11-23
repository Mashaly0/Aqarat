using System;

namespace Aqarat.Application.DTOs
{
    public class PropertyRequestSummaryDto
    {
        public int Purpose { get; set; }
        public long Id { get; set; }
        public string Title { get; set; } // For example "Buy a Property" or "Rent a Property"
        public string Address { get; set; } // ✅ العنوان (المدينة + الأحياء)
        public int? Area { get; set; } // ✅ المساحة المطلوبة بالمتر المربع
        public string? Price { get; set; } // ✅ السعر المحدد (شراء أو إيجار) يتم فيه عرض ال min و max من و إلى
        public string PaymentType { get; set; } // = PurchasePaymentType في Property { get; set; } // نوع الدفع عند الشراء (1=نقدي, 2=أقساط,3= نقدي + أقساط)
        public decimal? MinMonthlyRent { get; set; }
        public decimal? MaxMonthlyRent { get; set; }
        public decimal? MinYearlyRent { get; set; }
        public decimal? MaxYearlyRent { get; set; }
        public decimal? MinPurchasePrice { get; set; }
        public decimal? MaxPurchasePrice { get; set; }
    }
}
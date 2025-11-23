using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.DTOs
{
    public class PropertyRequestDto
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public byte Purpose { get; set; } // 1 = شراء, 2 = إيجار
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal? MinMonthlyRent { get; set; }
        public decimal? MaxMonthlyRent { get; set; }
        public decimal? MinYearlyRent { get; set; }
        public decimal? MaxYearlyRent { get; set; }
        public decimal? MinPurchasePrice { get; set; }
        public decimal? MaxPurchasePrice { get; set; }

        public byte PurchasePaymentType { get; set; } // 1 = نقدي, 2 = تمويل عقاري , 3 = نقدي + تمويل عقاري
        public int? RequiredArea { get; set; } // مساحة العقار المطلوبة بالمتر 
        public Guid PropertyCategoryId { get; set; }
        public string? PropertyCategoryName { get; set; }

        public Guid PropertyTypeId { get; set; }
        public string? PropertyTypeName { get; set; }

        public int CityId { get; set; }
        public string? CityName { get; set; }

        public List<int> DistrictIds { get; set; } = new List<int>();
        public List<string> DistrictNames { get; set; } = new List<string>();

        public bool IsFeatured { get; set; }
        public string? AdditionalDetails { get; set; }
        public string? ContactPhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }

        public byte Status { get; set; } = 0; // 0 = قيد المراجعة, 1 = مقبول, 2 = مرفوض
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsClosed { get; set; } = false;

    }
    public class PropertyTypeDto
    {
        public Guid PropertyTypeId { get; set; }
        public string PropertyTypeName { get; set; }
    }
}

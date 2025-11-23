using Aqarat.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyRequest
    {
        public long Id { get; set; } // معرف الطلب

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public byte Purpose { get; set; } // الغرض من الطلب (1=شراء, 2=إستئجار)

        public decimal? MinMonthlyRent { get; set; }
        public decimal? MaxMonthlyRent { get; set; }
        public decimal? MinYearlyRent { get; set; }
        public decimal? MaxYearlyRent { get; set; }
        public decimal? MinPurchasePrice { get; set; }
        public decimal? MaxPurchasePrice { get; set; }

        public byte PurchasePaymentType { get; set; } // نوع الدفع عند الشراء (1=نقدي, 2=أقساط,3= نقدي + أقساط)
        public int? RequiredArea { get; set; } // مساحة العقار المطلوبة بالمتر 
        public Guid PropertyCategoryId { get; set; }
        public PropertyCategory PropertyCategory { get; set; }

        public Guid PropertyTypeId { get; set; }
        public PropertyType PropertyType { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public bool IsFeatured { get; set; } = true; //This is a paid service so it always true

        public string? AdditionalDetails { get; set; } // معلومات إضافية
        public string? ContactPhoneNumber { get; set; } // ✅ رقم الهاتف للتواصل
        public string? WhatsAppNumber { get; set; }     // ✅ رقم الواتساب للتواصل

        public byte Status { get; set; } = 1; // Under review = 1, Accepted = 2 , Rejected = 3

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsClosed { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public ModerationStatus ReviewStatus { get; set; } = ModerationStatus.Pending;
        public string? LastReviewReason { get; set; }
        public DateTime? LastReviewedAt { get; set; }
        public string? LastReviewedByUserId { get; set; }


        public ICollection<PropertyRequestDistrict> Districts { get; set; } = new List<PropertyRequestDistrict>();
        public ICollection<PropertyRequestResponse> Responses { get; set; } = new List<PropertyRequestResponse>();
    }

}

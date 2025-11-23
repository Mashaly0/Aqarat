using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class PropertyRequestSimpleDto
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public byte Purpose { get; set; }

        public decimal? MinMonthlyRent { get; set; }
        public decimal? MaxMonthlyRent { get; set; }
        public decimal? MinYearlyRent { get; set; }
        public decimal? MaxYearlyRent { get; set; }
        public decimal? MinPurchasePrice { get; set; }
        public decimal? MaxPurchasePrice { get; set; }

        public byte? PurchasePaymentType { get; set; }
        public int? RequiredArea { get; set; }

        public string? PropertyCategoryName { get; set; }
        public string? PropertyTypeName { get; set; }
        public string? CityName { get; set; }

        public bool? IsFeatured { get; set; }

        public string? ContactPhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }

        public byte? Status { get; set; }

        public List<string> DistrictNames { get; set; } = new();
    }

}

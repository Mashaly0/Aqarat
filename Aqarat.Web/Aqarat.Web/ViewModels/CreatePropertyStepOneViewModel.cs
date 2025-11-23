using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.ViewModels
{
    public class CreatePropertyStepOneViewModel
    {
        public string UserId { get; set; }

        [Required]
        public byte? Purpose { get; set; } // 1 Rent, 2 Sale

        public byte? RentType { get; set; }  // 1 = Monthly, 2 = Yearly, 3 = Both
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }

        public byte? SaleType { get; set; }  // 1 = Fixed, 2 = Auction
        public decimal? SalePrice { get; set; }
        public byte? PurchasePaymentType { get; set; } // نوع الدفع عند الشراء (1=نقدي, 2=أقساط,3= نقدي + أقساط)
        public decimal? AuctionStartPrice { get; set; }
        public decimal? AuctionMaxPrice { get; set; }
        public DateTime? AuctionStartDate { get; set; }
        public int? AuctionDurationDays { get; set; }

        public bool IsNegotiable { get; set; }

        [Required]
        public int CityId { get; set; }
        [Required]
        public int DistrictId { get; set; }
        public string? CityName { get; set; }
        public string? DistrictName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? GoogleDistrict { get; set; }

        public bool IsDraft { get; set; } = true;
    }
}

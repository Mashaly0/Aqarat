using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetTopologySuite.Geometries;
using Aqarat.Domain.Enums;


namespace Aqarat.Domain.Entities
{
    public class Property
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public byte? Purpose { get; set; } // 1 Rent, 2 Sale
        public byte? RentType { get; set; }  // 1 = Monthly, 2 = Yearly, 3 = Both
        public byte? SaleType { get; set; }  // 1 = Fixed, 2 = Auction
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public byte? PurchasePaymentType { get; set; } // نوع الدفع عند الشراء (1=نقدي, 2=أقساط,3= نقدي + أقساط)
        public decimal? AuctionStartPrice { get; set; }
        public decimal? AuctionMaxPrice { get; set; }
        public DateTime? AuctionStartDate { get; set; }
        public int? AuctionDurationDays { get; set; }

        public bool IsNegotiable { get; set; } = false;

        public int? CityId { get; set; }
        public City? City { get; set; }

        public int? DistrictId { get; set; }
        public District? District { get; set; }

        public Guid? CategoryId { get; set; }
        public PropertyCategory? Category { get; set; }

        public Guid? PropertyTypeId { get; set; }
        public PropertyType? PropertyType { get; set; }

        public byte? NorthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? NorthBoundaryValue { get; set; }

        public byte? SouthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? SouthBoundaryValue { get; set; }

        public byte? EastBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? EastBoundaryValue { get; set; }

        public byte? WestBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? WestBoundaryValue { get; set; }

        public bool IsFeatured { get; set; } = false;
        public string? FALLicenseNumber { get; set; }
        public string? AdditionalDetails { get; set; }
        public string? GoogleDistrict { get; set; }

        public byte? PropertyStatusId { get; set; } = 0;
        public PropertyStatus? PropertyStatus { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public NetTopologySuite.Geometries.Point? Location { get; set; }
        public bool IsDraft { get; set; } = true; // When all the Propertie inputs are completed, this MUST be false
        public bool IsActive { get; set; } = false;
        public int? ViewsCount { get; set; }

        public string? BusinessOwnerId { get; set; }
        public ApplicationUser? BusinessOwner { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public ModerationStatus ReviewStatus { get; set; } = ModerationStatus.Pending;
        public string? LastReviewReason { get; set; }
        public DateTime? LastReviewedAt { get; set; }
        public string? LastReviewedByUserId { get; set; }


        // Navigation
        public ICollection<PropertyMedia> PropertyMedia { get; set; }
        public ICollection<PropertyAttributeValue> PropertyAttributeValues { get; set; }
        public ICollection<PropertyFeatureValue> PropertyFeatureValues { get; set; }
        public ICollection<PropertyView> PropertyViews { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;

namespace Aqarat.Domain.Entities
{
    public class FullPropertyDetailsDto
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public byte? Purpose { get; set; }
        //public string? PropertyCategoryName { get; set; }
        //public string? PropertyTypeName { get; set; }
        public byte? RentType { get; set; }
        public byte? SaleType { get; set; }
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public byte? PurchasePaymentType { get; set; }
        public decimal? AuctionStartPrice { get; set; }
        public decimal? AuctionMaxPrice { get; set; }
        public DateTime? AuctionStartDate { get; set; }
        public int? AuctionDurationDays { get; set; }

        public bool IsNegotiable { get; set; }
        public int? CityId { get; set; }
        //public string? CityName { get; set; }
        public int? DistrictId { get; set; }
        //public string? DistrictName { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? PropertyTypeId { get; set; }


        public byte? NorthBoundaryType { get; set; }
        public string? NorthBoundaryValue { get; set; }
        public byte? SouthBoundaryType { get; set; }
        public string? SouthBoundaryValue { get; set; }
        public byte? EastBoundaryType { get; set; }
        public string? EastBoundaryValue { get; set; }
        public byte? WestBoundaryType { get; set; }
        public string? WestBoundaryValue { get; set; }

        public bool IsFeatured { get; set; }
        public string? FALLicenseNumber { get; set; }
        public string? AdditionalDetails { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? GoogleDistrict { get; set; }

        public List<PropertyAttributeValueDto> Attributes { get; set; }
        public List<PropertyFeatureValueDto> Features { get; set; }
        public List<PropertyMediaDto> Media { get; set; }
    }

}

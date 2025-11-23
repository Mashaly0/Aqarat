using System;
using System.Collections.Generic;

namespace Aqarat.Application.DTOs
{
    public class PropertyDto
    {
        //  Basic Info
        public long Id { get; set; }
        public string? Purpose { get; set; }
        public string? PurchasePaymentType { get; set; }
        public string? PropertyCategoryName { get; set; }
        public string? PropertyTypeName { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? Price { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? GoogleDistrict { get; set; }
        public bool IsFeatured { get; set; } = false;
        public bool IsFavorited { get; set; } = false;
        public string? MainImage { get; set; }
        public int? NumberOfRooms { get; set; }
        public int? NumberOfBathrooms { get; set; }
        public int? PropertyArea { get; set; }
    }
    public class PropertySearch()
    {
        public int? purpose {get; set;}
        public Guid? categoryId {get; set;}
        public Guid? propertyTypeId {get; set;}
        public int? minRentPrice {get; set;}
        public int? maxRentPrice {get; set;}
        public int? minSalePrice {get; set;}
        public int? maxSalePrice {get; set;}
        public int? minArea {get; set;}
        public int? maxArea {get; set;}
        public int? minRooms {get; set;}
        public int? maxRooms {get; set;}
        public int? minBathrooms {get; set;}
        public int? maxBathrooms { get; set; }
    }
}

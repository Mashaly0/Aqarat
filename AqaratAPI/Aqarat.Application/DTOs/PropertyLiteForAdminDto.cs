using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyLiteForAdminDto
    {
        //  Basic Info
        public long Id { get; set; }
        public string? Purpose { get; set; }
        public string? PurchasePaymentType { get; set; }
        public string? PropertyCategoryName { get; set; }
        public string? PropertyTypeName { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public int? DistrictId { get; set; }
        public string? Price { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public string? FALLicenseNumber { get; set; }
        public bool? IsNegotiable { get; set; } = false;
        public bool IsFeatured { get; set; } = false;
        public string? MainImage { get; set; }
        public int? NumberOfRooms { get; set; }
        public int? NumberOfBathrooms { get; set; }
        public int? PropertyArea { get; set; }
        public bool? IsActive { get; set; }   // غير موجود
        public bool? IsDeleted { get; set; }  // غير موجود
        public int? PropertyStatusId { get; set; } // غير موجود
        public string? PropertyStatusName { get; set; } // (اختياري للعرض)

    }
}

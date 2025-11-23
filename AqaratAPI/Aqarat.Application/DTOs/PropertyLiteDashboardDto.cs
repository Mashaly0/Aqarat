using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyLiteDashboardDto
    {
        //  Basic Info
        public long Id { get; set; }
        public string? UserId { get; set; }
        public string? Purpose { get; set; }
        public string? MonthlyOrYearly { get; set; }
        public string? PurchasePaymentType { get; set; }
        public string? PropertyCategoryName { get; set; }
        public string? PropertyTypeName { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public int? DistrictId { get; set; }
        public string? Price { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsNegotiable { get; set; }
        public string? FALLicenseNumber { get; set; }
        public string? MainImage { get; set; }
        public int? NumberOfRooms { get; set; }
        public int? NumberOfBathrooms { get; set; }
        public int? PropertyArea { get; set; }
        public string? PropertyStatusId { get; set; }
        public string? CreatedUserName { get; set; }
        public string? BusinessOwnerName { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}

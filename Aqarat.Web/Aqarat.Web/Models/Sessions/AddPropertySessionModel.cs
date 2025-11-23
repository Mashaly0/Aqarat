namespace Aqarat.Web.Models.Sessions
{
    public class AddPropertySessionModel
    {
        public long? PropertyId { get; set; }
        public Guid PropertyCategoryId { get; set; }
        public Guid PropertyTypeId { get; set; }
        public string? UserId { get; set; }

        public byte? Purpose { get; set; }
        public byte? RentType { get; set; }
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }
        public byte? SaleType { get; set; }
        public decimal? SalePrice { get; set; }
        public byte? PurchasePaymentType { get; set; } // نوع الدفع عند الشراء (1=نقدي, 2=أقساط,3= نقدي + أقساط)
        public bool IsNegotiable { get; set; }

        public int? CityId { get; set; }
        public int? DistrictId { get; set; }
        public string? CityName { get; set; }
        public string? DistrictName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? GoogleDistrict { get; set; }

        public bool IsDraft { get; set; } = true;
    }
}
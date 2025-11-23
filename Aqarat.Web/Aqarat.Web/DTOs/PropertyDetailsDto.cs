using System.Globalization;

namespace Aqarat.Web.DTOs
{
    public class PropertyDetailsDto
    {
        // بيانات أساسية
        public long Id { get; set; }
        public byte? Purpose { get; set; }             // 1=إيجار، 2=بيع
        public string PurposeText { get; set; }        // Rent/إيجار أو Sale/بيع

        public byte? RentType { get; set; }            // 1=شهري،2=سنوي،3=كليهما
        public string RentTypeText { get; set; }

        public byte? SaleType { get; set; }            // 1=ثابت،2=مزاد
        public string SaleTypeText { get; set; }

        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }
        public decimal? SalePrice { get; set; }

        public byte? PurchasePaymentType { get; set; } // 1=نقدي،2=تمويل،3=نقدي+تمويل
        public string PurchasePaymentTypeText { get; set; }
        public int NumberOfRooms { get; set; }
        public int NumberOfBathrooms { get; set; }
        public int PropertyArea { get; set; }

        public decimal? AuctionStartPrice { get; set; }
        public decimal? AuctionMaxPrice { get; set; }
        public DateTime? AuctionStartDate { get; set; }
        public int? AuctionDurationDays { get; set; }

        public bool IsNegotiable { get; set; }
        public bool IsFeatured { get; set; }
        public string FALLicenseNumber { get; set; }
        public string AdditionalDetails { get; set; }

        // الموقع
        public int? CityId { get; set; }
        public string CityName { get; set; }
        public int? DistrictId { get; set; }
        public string DistrictName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string GoogleDistrict { get; set; }

        // الحالة
        public byte PropertyStatusId { get; set; }

        // المتفرقات
        public bool IsDraft { get; set; }
        public bool IsActive { get; set; }
        public int? ViewsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // علاقات
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public Guid? PropertyTypeId { get; set; }
        public string PropertyTypeName { get; set; }

        public string UserId { get; set; }
        public string CreatedByName { get; set; }
        public string BusinessOwnerId { get; set; }
        public string BusinessOwnerName { get; set; }
        public string BusinessOwnerPhone { get; set; }  // رقم الهاتف
        public string BusinessOwnerWhatsApp { get; set; }  // رقم الواتساب
        public string BusinessOwnerLogo { get; set; }   // ← جديد

        //الحدود
        public byte? NorthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? NorthBoundaryValue { get; set; }

        public byte? SouthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? SouthBoundaryValue { get; set; }

        public byte? EastBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? EastBoundaryValue { get; set; }

        public byte? WestBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? WestBoundaryValue { get; set; }

        // القوائم المرتبطة
        public List<PropertyMediaDto> Media { get; set; }
        public List<PropertyAttributeValueDto> Attributes { get; set; }
        public List<PropertyFeatureValueDto> Features { get; set; }
        public string PropertyPrice
        {
            get
            {
                decimal result = SalePrice??0;
                if (Purpose == 1)
                {
                    result= (RentMonthlyPrice ?? RentYearlyPrice)??0;
                }
                return result.ToString("###,###,###.00", CultureInfo.InvariantCulture);
            }
        }
        public string PriceType
        {
            get
            {
                string result = Purpose==1? RentTypeText: SaleTypeText;
               
                return result;
            }
        }
    }
}

namespace Aqarat.Web.DTOs
{
    public class CreatePropertyStepOneDto
    {
        //[Required(ErrorMessage = "User ID is required.")]
        public string? UserId { get; set; }  //  اجعل الحقل مطلوبًا
        /// <summary>
        /// Purpose: 1 = Rent, 2 = Sale.
        /// </summary>
        //[Required(ErrorMessage = "Purpose is required.")]
        public byte? Purpose { get; set; }

        // Rent-specific fields (if Purpose == 1)
        public byte? RentType { get; set; }    // 1 = Monthly, 2 = Yearly
        public decimal? RentMonthlyPrice { get; set; }
        public decimal? RentYearlyPrice { get; set; }

        // Sale-specific fields (if Purpose == 2)
        public byte? SaleType { get; set; }    // 1 = Fixed, 2 = Auction, 3 = Installment
        public decimal? SalePrice { get; set; }
        public decimal? AuctionStartPrice { get; set; }
        public decimal? AuctionMaxPrice { get; set; }
        public DateTime? AuctionStartDate { get; set; }
        public int? AuctionDurationDays { get; set; }

        //[Required(ErrorMessage = "Negotiability must be specified.")]
        public bool IsNegotiable { get; set; } = false;

        // Location info: City & District IDs
        //[Required(ErrorMessage = "City is required.")]
        public int? CityId { get; set; }

        //[Required(ErrorMessage = "District is required.")]
        public int? DistrictId { get; set; }

        // Coordinates: these will be used to build the spatial Point on the backend.
        //[Required(ErrorMessage = "Latitude is required.")]
        public decimal? Latitude { get; set; }

        //[Required(ErrorMessage = "Longitude is required.")]
        public decimal? Longitude { get; set; }
        //[Required(ErrorMessage = "Additional Details are required.")]
        public string? GoogleDistrict { get; set; }
        /// <summary>
        /// Initially the property is a draft.
        /// </summary>
        public bool IsDraft { get; set; } = true;
    }

}

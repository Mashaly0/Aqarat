namespace Aqarat.Web.DTOs.Dashboard
{
    public class AdminUpdateUserDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }

        public bool? IsPhoneVerified { get; set; }
        public Guid? UserTypeId { get; set; }
        public string? UserTypeName { get; set; }
        public bool? IsVerifiedByAbsher { get; set; }

        public string? BusinessName { get; set; }
        public string? BusinessLogo { get; set; }
        public string? ContactPhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }

        public int? CityId { get; set; }
        public string? CityName { get; set; }

        public int? DistrictId { get; set; }
        public string? DistrictName { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? CommercialRegistrationNumber { get; set; }
        public string? CommercialRegistrationPhoto { get; set; }
        public bool? IsCommercialRegistrationVerified { get; set; }

        public string? AqaratUniqueId { get; set; }
        public string? ReferrerAqaratUniqueId { get; set; }

        public string? OtpCode { get; set; }
        public DateTime? OtpExpiryTime { get; set; }

        public bool? IsFeatured { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public int ReviewStatus { get; set; } // 0=Pending, 1=Approved, 2=Rejected
        public string? LastReviewReason { get; set; }
        public DateTime? LastReviewedAt { get; set; }
        public string? LastReviewedByUserId { get; set; }

    }

}

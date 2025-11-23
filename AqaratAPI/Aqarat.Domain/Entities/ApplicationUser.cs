using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Aqarat.Domain.Enums;

namespace Aqarat.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(15)]
        public override string UserName { get; set; } // Phone Number as Username

        public bool IsPhoneVerified { get; set; } = false;
        public Guid? UserTypeId { get; set; }

        [ForeignKey("UserTypeId")]
        public UserType? UserType { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        public string? nationalId { get; set; }
        public string? transId { get; set; }
        public string? random { get; set; }

        public bool IsVerifiedByAbsher { get; set; } = false;

        public string? BusinessName { get; set; }
        public string? BusinessLogo { get; set; }
        public string? ContactPhoneNumber { get; set; } // رقم الهاتف للتواصل
        public string? WhatsAppNumber { get; set; } // رقم الواتساب
        public int? CityId { get; set; }
        public City? City { get; set; }
        public int? DistrictId { get; set; }
        public District? District { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        [JsonIgnore]
        public NetTopologySuite.Geometries.Point? Location { get; set; }

        [MaxLength(50)]
        public string? CommercialRegistrationNumber { get; set; }

        public string? CommercialRegistrationPhoto { get; set; }

        public bool IsCommercialRegistrationVerified { get; set; } = false;

        [Required, MaxLength(50)]
        public string AqaratUniqueId { get; set; } // Format: AQxxxxxxxx

        public string? ReferrerAqaratUniqueId { get; set; } // FK to another user
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public string? OtpCode { get; set; } // Temporary OTP for password reset
        public DateTime? OtpExpiryTime { get; set; } // OTP expiry time
        public bool IsFeatured { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false; // تفعيل Soft Delete

        public ModerationStatus ReviewStatus { get; set; } = ModerationStatus.Pending;
        public string? LastReviewReason { get; set; }
        public DateTime? LastReviewedAt { get; set; }
        public string? LastReviewedByUserId { get; set; }
        public DateTime? DeletedAt { get; set; }

        public bool IsBlocked { get; set; } = false;
        public string? BlockReason { get; set; }
        public DateTime? BlockedAt { get; set; }


        public ICollection<User_FAL_Certificate> FAL_Certificates { get; set; }



        public void SetDeleted()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

    }



}

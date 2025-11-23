using System.ComponentModel.DataAnnotations;

namespace Aqarat.Application.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        public string? ReferrerAqaratUniqueId { get; set; }
        public string? UserTypeName { get; set; }

        public bool IsVerifiedByAbsher { get; set; } = false;

        // ✅ الحقول الخاصة بالسجل التجاري
        public string? BusinessName { get; set; }

        [MaxLength(50)]
        public string? CommercialRegistrationNumber { get; set; }

        public bool IsCommercialRegistrationVerified { get; set; } = false;
    }
}
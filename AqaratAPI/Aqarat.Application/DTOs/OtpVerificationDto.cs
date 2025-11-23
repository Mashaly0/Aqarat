using System.ComponentModel.DataAnnotations;

namespace Aqarat.Application.DTOs
{
    public class OtpVerificationDto
    {
        [Required, MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required, MaxLength(4)]
        public string OtpCode { get; set; }
    }
}
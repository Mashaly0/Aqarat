using System.ComponentModel.DataAnnotations;

namespace Aqarat.Application.DTOs
{
    public class LoginDto
    {
        [Required, MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
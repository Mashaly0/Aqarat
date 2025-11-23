using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class ResetPasswordDto
    {
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string NewPassword { get; set; }
    }

}

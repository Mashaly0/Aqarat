using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    // ------------------ Step Five: Additional Details & Featured Info ------------------
    public class CreatePropertyStepFiveDto
    {
        [Required(ErrorMessage = "PropertyId is required.")]
        public long PropertyId { get; set; }

        [Required(ErrorMessage = "Featured flag is required.")]
        public bool IsFeatured { get; set; }

        public string? FALLicenseNumber { get; set; }

        public string? AdditionalDetails { get; set; }
    }
}

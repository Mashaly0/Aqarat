using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    // ------------------ Step Four: Property Media ------------------
    public class CreatePropertyStepFourDto
    {
        [Required(ErrorMessage = "PropertyId is required.")]
        public long PropertyId { get; set; }

        public byte? FileType { get; set; } // 1 = Image, 2 = Video

        public string? FileName { get; set; }

        public int SortOrder { get; set; } = 0;

        public bool IsMain { get; set; } = false;
    }
}

using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.DTOs
{
    public class AddPropertyStepFiveDto
    {
        [Required(ErrorMessage = "PropertyId is required.")]
        public long PropertyId { get; set; }

        public byte? FileType { get; set; } // 1 = Image, 2 = Video

        public string? FileName { get; set; }

        public int SortOrder { get; set; } = 0;

        public bool IsMain { get; set; } = false;
    }
}

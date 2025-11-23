using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    // ------------------ Step Three: Property Features ------------------
    public class CreatePropertyStepThreeDto
    {
        [Required(ErrorMessage = "PropertyId is required.")]
        public long PropertyId { get; set; }

        public List<PropertyFeatureValueDto> PropertyFeatures { get; set; } = new List<PropertyFeatureValueDto>();
    }

    public class PropertyFeatureValueDto
    {
        [Required(ErrorMessage = "Feature ID is required.")]
        public Guid PropertyFeatureId { get; set; }
        //public string? FeatureName { get; set; }

        [Required(ErrorMessage = "Feature value is required.")]
        public string Value { get; set; }
        public byte? PropertyFeatureType { get; set; }
        public string? PropertyFeatureName { get; set; }
        public string? PropertyFeatureUnit { get; set; }

    }
}

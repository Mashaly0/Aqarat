using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyFeatureDto
    {
        public Guid PropertyFeatureId { get; set; }
        public string PropertyFeatureName { get; set; }
        public byte PropertyFeatureType { get; set; }
        public string? PropertyFeatureUnit { get; set; }
        public string? PropertyFeatureOptions { get; set; }
        public string? PropertyFeatureDescriptions { get; set; }
        public bool? IsRequired { get; set; } = false;
        public int? SortOrder { get; set; } = 0;
    }
}

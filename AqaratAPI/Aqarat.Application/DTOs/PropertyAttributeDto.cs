using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyAttributeDto
    {
        public Guid PropertyAttributeId { get; set; }
        public string PropertyAttributeName { get; set; }
        public byte PropertyAttributeType { get; set; }
        public string PropertyAttributeUnit { get; set; }
        public string? PropertyAttributeOptions { get; set; }
        public string? PropertyAttributeDescriptions { get; set; }
        public bool? IsRequired { get; set; } = false;
        public int? SortOrder { get; set; } = 0;
    }
}

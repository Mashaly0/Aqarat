using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyAttribute
    {
        public Guid Id { get; set; }
        public string PropertyAttributeNameEn { get; set; }
        public string PropertyAttributeNameAr { get; set; }

        public byte PropertyAttributeType { get; set; }   //   1 = Number , 2 = Boolean , 3 = Select , 4 = SelectAndString , 5 = SelectAndNumber, 6 = MultiSelect , 7 = MultiSelectAndString , 8 = MultiSelectAndNumber
        public string PropertyAttributeUnitEn { get; set; }            // e.g. "sqm", "m", "km", "room"
        public string PropertyAttributeUnitAr { get; set; }

        public string? PropertyAttributeOptionsEn { get; set; }         //  JSON if Select or MultiSelect, Options are
        public string? PropertyAttributeOptionsAr { get; set; }                                                              //  divided by "," (comma)
        public string? PropertyAttributeDescriptionsEn { get; set; }         // JSON for SelectAndString,// SelectAndNumber, MultiSelectAndString, and MultiSelectAndNumber types. Provides a description for the textbox field to guide the user on what to enter.
        public string? PropertyAttributeDescriptionsAr { get; set; }
        // Navigation
        public int? SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public ICollection<PropertyAttributeMapping> AttributeMappings { get; set; }
        public ICollection<PropertyAttributeValue> PropertyAttributeValues { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyFeature
    {
        public Guid Id { get; set; }
        public string PropertyFeatureNameEn { get; set; }
        public string PropertyFeatureNameAr { get; set; }

        public byte PropertyFeatureType { get; set; }  //   1 = Number , 2 = Boolean , 3 = Select , 4 = SelectAndString , 5 = SelectAndNumber, 6 = MultiSelect , 7 = MultiSelectAndString , 8 = MultiSelectAndNumber, 9 = BooleanButtonWithIcon
        public string? PropertyFeatureUnitEn { get; set; }            // e.g. "sqm", "m", "km"
        public string? PropertyFeatureUnitAr { get; set; }

        public string? PropertyFeatureOptionsEn { get; set; }         // JSON if MultiSelect
        public string? PropertyFeatureOptionsAr { get; set; }         // JSON if MultiSelect
        public string? PropertyFeatureDescriptionsEn { get; set; }         // JSON for SelectAndString, SelectAndNumber, MultiSelectAndString, MultiSelectAndNumber, and BooleanButtonWithIcon types. Provides a description for the textbox field to guide the user on what to enter.
        public string? PropertyFeatureDescriptionsAr { get; set; }
        public int? SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public ICollection<PropertyFeatureMapping> FeatureMappings { get; set; }
        public ICollection<PropertyFeatureValue> PropertyFeatureValues { get; set; }
    }
}

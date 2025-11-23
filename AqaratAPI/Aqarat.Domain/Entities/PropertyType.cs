using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyType
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string PropertyTypeNameEn { get; set; }
        public string PropertyTypeNameAr { get; set; }
        public int? SortOrder { get; set; } = 0;
        // Audit / Soft-delete:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public PropertyCategory PropertyCategory { get; set; }
        public ICollection<PropertyAttribute> PropertyAttributes { get; set; }
        public ICollection<PropertyFeatureValue> PropertyFeatureValues { get; set; }
        public ICollection<Property> Properties { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyCategory
    {
        public Guid Id { get; set; }

        public string PropertyCategoryNameEn { get; set; }
        public string PropertyCategoryNameAr { get; set; }
        public int SortOrder { get; set; }

        // Audit / Soft-delete:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public ICollection<PropertyType> PropertyTypes { get; set; }
    }

}

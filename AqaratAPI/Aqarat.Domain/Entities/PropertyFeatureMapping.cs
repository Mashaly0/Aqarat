using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyFeatureMapping
    {
        public int Id { get; set; }

        public Guid PropertyFeatureId { get; set; }
        public PropertyFeature PropertyFeature { get; set; }

        public Guid PropertyCategoryId { get; set; }
        public PropertyCategory PropertyCategory { get; set; }

        public Guid PropertyTypeId { get; set; }
        public PropertyType PropertyType { get; set; }

        public int SortOrder { get; set; } = 0;
        public bool IsRequired { get; set; } = false;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}

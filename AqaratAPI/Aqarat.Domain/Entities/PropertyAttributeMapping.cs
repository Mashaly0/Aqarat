using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyAttributeMapping
    {
        public int Id { get; set; }

        public Guid PropertyAttributeId { get; set; }
        public PropertyAttribute PropertyAttribute { get; set; }

        public Guid PropertyCategoryId { get; set; }
        public PropertyCategory PropertyCategory { get; set; }

        public Guid PropertyTypeId { get; set; }
        public PropertyType PropertyType { get; set; }

        public int SortOrder { get; set; }
        public bool IsRequired { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }

}

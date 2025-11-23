using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyAttributeValue
    {
        public long Id { get; set; }
        public long PropertyId { get; set; }
        public Property Property { get; set; }
        public Guid PropertyAttributeId { get; set; }
        public PropertyAttribute PropertyAttribute { get; set; }
        public string Value { get; set; }
        // Audit / Soft-delete fields:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}

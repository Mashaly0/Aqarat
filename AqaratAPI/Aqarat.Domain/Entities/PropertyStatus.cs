using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyStatus
    {
        public byte Id { get; set; }
        public string StatusName { get; set; }
        // Audit / Soft-delete fields:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        // You could have a navigation to Properties if you like
        public ICollection<Property> Properties { get; set; }
    }

}

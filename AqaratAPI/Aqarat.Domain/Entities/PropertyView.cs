using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyView
    {
        public Guid Id { get; set; }
        public long PropertyId { get; set; }
        public Property Property { get; set; }

        // The user may be null if it's anonymous
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime ViewTime { get; set; }
        public string Source { get; set; }

        // Soft-delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}

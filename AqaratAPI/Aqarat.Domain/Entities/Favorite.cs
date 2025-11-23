using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class Favorite
    {
        public long Id { get; set; } // Primary Key
        public string UserId { get; set; } // User ID
        public ApplicationUser User { get; set; }

        public long PropertyId { get; set; } // Property ID
        public Property Property { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}

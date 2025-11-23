using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class Region
    {
        public int Id { get; set; }

        public string RegionNameEn { get; set; }
        public string RegionNameAr { get; set; }
        public int? SortOrder { get; set; } = 0;

        // Audit / Soft-delete
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public ICollection<City> Cities { get; set; } = new List<City>();
    }

}

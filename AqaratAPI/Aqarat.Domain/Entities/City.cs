using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class City
    {
        public int Id { get; set; }
        public int? RegionId { get; set; }
        public string CityNameEn { get; set; }
        public string CityNameAr { get; set; }
        public int SortOrder { get; set; } = 0;

        // Audit / Soft-delete:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public Region Region { get; set; }
        public ICollection<District> Districts { get; set; } = new List<District>();
    }

}

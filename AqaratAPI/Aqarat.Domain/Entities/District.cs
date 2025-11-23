using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class District
    {
        public int Id { get; set; }
        public int CityId { get; set; }

        public string DistrictNameEn { get; set; }
        public string DistrictNameAr { get; set; }
        public int SortOrder { get; set; } = 0;

        // Audit / Soft-delete:
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public City City { get; set; }
        public ICollection<DistrictRating> DistrictRatings { get; set; } = new List<DistrictRating>();
        public ICollection<DistrictRatingMVP> DistrictRatingsMVP { get; set; } = new List<DistrictRatingMVP>();

    }
}

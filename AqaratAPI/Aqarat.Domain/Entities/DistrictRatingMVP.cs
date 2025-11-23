using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class DistrictRatingMVP
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [Required]
        public int DistrictId { get; set; }
        public District District { get; set; }

        [Required]
        public Guid CriterionId { get; set; }
        public DistrictRatingCriterionMVP Criterion { get; set; }

        [Range(1, 5)]
        public int Stars { get; set; }

        [MaxLength(2000)]
        public string? Comment { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

}

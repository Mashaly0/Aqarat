using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class BulkDistrictRatingDto
    {
        public string UserId { get; set; }
        public int DistrictId { get; set; }
        public List<CriterionRatingDto> Ratings { get; set; }
        public string? Comment { get; set; }
    }
    public class CriterionRatingDto
    {
        public Guid CriterionId { get; set; }
        public int Stars { get; set; } // 1 to 5
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CreateDistrictRatingDto
    {
        public string UserId { get; set; }
        public int DistrictId { get; set; }
        public Guid CriterionId { get; set; }
        public int Stars { get; set; } // 1-5
    }

}

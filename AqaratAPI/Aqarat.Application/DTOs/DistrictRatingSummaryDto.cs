using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class DistrictRatingSummaryDto
    {
        public Guid CriterionId { get; set; }
        public string CriterionName { get; set; }
        public double AverageStars { get; set; }
        public int TotalRatings { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class DistrictCriterionWithUserRatingDto
    {
        public Guid CriterionId { get; set; }
        public string CriterionName { get; set; }
        public int? UserRating { get; set; } // null إذا لم يقم المستخدم بالتقييم
    }

}

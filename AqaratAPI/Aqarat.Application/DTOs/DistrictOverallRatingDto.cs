using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class DistrictOverallRatingDto
    {
        public int OverallRating { get; set; } // Rounded 1-5
        public int TotalUsersRated { get; set; }
    }
}

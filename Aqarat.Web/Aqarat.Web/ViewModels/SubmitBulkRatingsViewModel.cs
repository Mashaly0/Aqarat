using System;
using System.Collections.Generic;

namespace Aqarat.Web.ViewModels
{
    public class CriterionRatingViewModel
    {
        /// <summary>
        /// Unique identifier of the rating criterion
        /// </summary>
        public Guid CriterionId { get; set; }

        /// <summary>
        /// Number of stars assigned (1–5)
        /// </summary>
        public int Stars { get; set; }
    }

    public class SubmitBulkRatingsViewModel
    {
        /// <summary>
        /// Identifier of the user submitting the ratings
        /// </summary>
        public string UserId { get; set; }

        public int CityId { get; set; }


        /// <summary>
        /// Unique identifier of the district being rated
        /// </summary>
        public int DistrictId { get; set; }

        /// <summary>
        /// List of individual criterion ratings
        /// </summary>
        public List<CriterionRatingViewModel> Ratings { get; set; } = new();

        /// <summary>
        /// Optional overall comment from the user
        /// </summary>
        public string? Comment { get; set; }

        public string SuccessToken { get; set; } = "";


    }
}

using Aqarat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IDistrictRatingService
    {
        Task<ResponseDto<List<MemberDto>>> GetRegisteredMembersAsync();
        Task<ResponseDto<List<MemberDto>>> GetVotedMembersAsync();

        Task<ResponseDto<object>> SubmitBulkRatingsAsync(BulkDistrictRatingDto dto, string language);
        Task<ResponseDto<object>> SubmitRatingAsync(string userId, CreateDistrictRatingDto dto);
        Task<ResponseDto<List<DistrictRatingSummaryDto>>> GetDistrictRatingsAsync(int districtId, string language);
        Task<ResponseDto<DistrictOverallRatingDto>> GetDistrictOverallRatingAsync(int districtId);
    }

}

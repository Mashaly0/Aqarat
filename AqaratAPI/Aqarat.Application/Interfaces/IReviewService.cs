using Aqarat.Application.DTOs;
using Aqarat.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IReviewService
    {
        Task<ResponseDto<object>> SubmitAsync(ReviewResourceType type, string resourceId, string actorUserId, string? reason, string language);
        Task<ResponseDto<object>> ApproveAsync(ReviewResourceType type, string resourceId, string adminUserId, string? reason, string language);
        Task<ResponseDto<object>> RejectAsync(ReviewResourceType type, string resourceId, string adminUserId, string reason, string language);
        Task<ResponseDto<object>> GetHistoryAsync(ReviewResourceType type, string resourceId);
    }

}

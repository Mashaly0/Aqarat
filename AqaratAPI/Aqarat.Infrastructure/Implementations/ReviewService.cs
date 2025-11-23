using System;
using System.Linq;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Entities;
using Aqarat.Domain.Enums;
using Aqarat.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Aqarat.Infrastructure.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _cfg;

        public ReviewService(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IConfiguration cfg)
        {
            _db = db;
            _userManager = userManager;
            _cfg = cfg;
        }

        public async Task<ResponseDto<object>> SubmitAsync(ReviewResourceType type, string resourceId, string actorUserId, string? reason, string language)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                switch (type)
                {
                    case ReviewResourceType.PropertyRequest:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.PropertyRequests.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = ModerationStatus.Pending;
                            entity.Status = AppConstants.UnderReviewStatusId;
                            entity.LastReviewReason = null;
                            entity.LastReviewedAt = null;
                            entity.LastReviewedByUserId = null;
                            break;
                        }
                    case ReviewResourceType.Advertisement:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.Advertisements.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = ModerationStatus.Pending;
                            entity.LastReviewReason = null;
                            entity.LastReviewedAt = null;
                            entity.LastReviewedByUserId = null;
                            break;
                        }
                    case ReviewResourceType.Property:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.Properties.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = ModerationStatus.Pending;
                            entity.PropertyStatusId = 0;
                            entity.IsActive = false;
                            entity.LastReviewReason = null;
                            entity.LastReviewedAt = null;
                            entity.LastReviewedByUserId = null;
                            break;
                        }
                    case ReviewResourceType.User:
                        {
                            var user = await _userManager.FindByIdAsync(resourceId);
                            if (user == null) return Fail("User not found", language, 404);

                            // وضع مراجعة للسجل التجاري (اختياري)
                            user.ReviewStatus = ModerationStatus.Pending;
                            user.LastReviewReason = null;
                            user.LastReviewedAt = null;
                            user.LastReviewedByUserId = null;
                            // لا نغير IsCommercialRegistrationVerified هنا
                            user.IsCommercialRegistrationVerified = false;
                            await _userManager.UpdateAsync(user);
                            break;
                        }
                    default:
                        return Fail("Unsupported type", language, 400);
                }

                _db.ReviewLogs.Add(new ReviewLog
                {
                    ResourceType = type,
                    ResourceId = resourceId,
                    Decision = ReviewDecision.Submitted,
                    Reason = reason,
                    ReviewerUserId = actorUserId, // صاحب الطلب
                    CreatedAt = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return new ResponseDto<object> { IsSuccess = true, StatusCode = 200, Message = Msg(language, "تم إرسال الطلب للمراجعة.", "Submitted for review.") };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Fail("Exception: " + ex.Message, language, 500);
            }
        }

        public async Task<ResponseDto<object>> ApproveAsync(ReviewResourceType type, string resourceId, string adminUserId, string? reason, string language)
            => await DecideAsync(type, resourceId, adminUserId, true, reason, language);

        public async Task<ResponseDto<object>> RejectAsync(ReviewResourceType type, string resourceId, string adminUserId, string reason, string language)
            => await DecideAsync(type, resourceId, adminUserId, false, reason, language);

        public async Task<ResponseDto<object>> GetHistoryAsync(ReviewResourceType type, string resourceId)
        {
            var history = await _db.ReviewLogs
                .Where(r => r.ResourceType == type && r.ResourceId == resourceId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                StatusCode = 200,
                Data = history
            };
        }

        private async Task<ResponseDto<object>> DecideAsync(ReviewResourceType type, string resourceId, string adminUserId, bool approve, string? reason, string language)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                switch (type)
                {
                    case ReviewResourceType.PropertyRequest:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.PropertyRequests.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = approve ? ModerationStatus.Approved : ModerationStatus.Rejected;
                            entity.Status = approve ? AppConstants.ApprovedStatusId : AppConstants.RejectedStatusId;
                            entity.LastReviewReason = approve ? null : reason;
                            entity.LastReviewedAt = DateTime.UtcNow;
                            entity.LastReviewedByUserId = adminUserId;
                            break;
                        }
                    case ReviewResourceType.Advertisement:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.Advertisements.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = approve ? ModerationStatus.Approved : ModerationStatus.Rejected;
                            entity.IsActive = approve ? true : false;
                            entity.IsVerified = approve ? true : false;
                            entity.LastReviewReason = approve ? null : reason;
                            entity.LastReviewedAt = DateTime.UtcNow;
                            entity.LastReviewedByUserId = adminUserId;
                            break;
                        }
                    case ReviewResourceType.Property:
                        {
                            if (!long.TryParse(resourceId, out var id))
                                return Fail("Invalid resource id", language, 400);

                            var entity = await _db.Properties.FindAsync(id);
                            if (entity == null) return Fail("Not found", language, 404);

                            entity.ReviewStatus = approve ? ModerationStatus.Approved : ModerationStatus.Rejected;
                            entity.PropertyStatusId = approve ? AppConstants.ApprovedStatusId : AppConstants.RejectedStatusId;
                            entity.IsActive = approve ? true : false;
                            entity.LastReviewReason = approve ? null : reason;
                            entity.LastReviewedAt = DateTime.UtcNow;
                            entity.LastReviewedByUserId = adminUserId;
                            break;
                        }
                    case ReviewResourceType.User:
                        {
                            var user = await _userManager.FindByIdAsync(resourceId);
                            if (user == null) return Fail("User not found", language, 404);

                            // السلوك المطلوب: ضبط الـ bool + (اختياري) حقول العرض
                            user.IsCommercialRegistrationVerified = approve;
                            user.ReviewStatus = approve ? ModerationStatus.Approved : ModerationStatus.Rejected;
                            user.LastReviewReason = approve ? null : reason;
                            user.LastReviewedAt = DateTime.UtcNow;
                            user.LastReviewedByUserId = adminUserId;

                            await _userManager.UpdateAsync(user);
                            break;
                        }
                    default:
                        return Fail("Unsupported type", language, 400);
                }

                _db.ReviewLogs.Add(new ReviewLog
                {
                    ResourceType = type,
                    ResourceId = resourceId,
                    Decision = approve ? ReviewDecision.Approved : ReviewDecision.Rejected,
                    Reason = reason,
                    ReviewerUserId = adminUserId,
                    CreatedAt = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = approve
                        ? Msg(language, "تمت الموافقة بنجاح.", "Approved successfully.")
                        : Msg(language, "تم الرفض بنجاح.", "Rejected successfully.")
                };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Fail("Exception: " + ex.Message, language, 500);
            }
        }

        private static ResponseDto<object> Fail(string msg, string lang, int code)
            => new ResponseDto<object> { IsSuccess = false, StatusCode = code, Message = Msg(lang, msg, msg) };

        private static string Msg(string lang, string ar, string en) => (lang?.StartsWith("ar") ?? false) ? ar : en;
    }
}
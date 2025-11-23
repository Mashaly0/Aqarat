using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Aqarat.Application.Utilities;

namespace Aqarat.Infrastructure.Implementations
{
    public class DistrictRatingService : IDistrictRatingService
    {
        private readonly ApplicationDbContext _context;

        public DistrictRatingService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ResponseDto<List<MemberDto>>> GetRegisteredMembersAsync()
        {
            var members = await _context.Users
                .Where(u => !u.IsDeleted)
                .Select(u => new MemberDto
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    PhoneNumber = u.PhoneNumber
                })
                .ToListAsync();

            return new ResponseDto<List<MemberDto>>
            {
                IsSuccess = true,
                Data = members
            };
        }

        public async Task<ResponseDto<List<MemberDto>>> GetVotedMembersAsync()
        {
            // get distinct user IDs who have voted in MVP ratings
            var votedUserIds = await _context.DistrictRatingsMVP
                .Select(r => r.UserId)
                .Distinct()
                .ToListAsync();

            var members = await _context.Users
                .Where(u => votedUserIds.Contains(u.Id) && !u.IsDeleted)
                .Select(u => new MemberDto
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    PhoneNumber = u.PhoneNumber
                })
                .ToListAsync();

            return new ResponseDto<List<MemberDto>>
            {
                IsSuccess = true,
                Data = members
            };
        }



        public async Task<ResponseDto<object>> SubmitBulkRatingsAsync(BulkDistrictRatingDto dto, string language)
        {
            foreach (var item in dto.Ratings)
            {
                if (item.Stars < 1 || item.Stars > 5)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("InvalidRatingValue", language)
                    };
                }

                var existing = await _context.DistrictRatingsMVP
                    .FirstOrDefaultAsync(r =>
                        r.UserId == dto.UserId &&
                        r.DistrictId == dto.DistrictId &&
                        r.CriterionId == item.CriterionId);

                if (existing != null)
                {
                    existing.Stars = item.Stars;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.DistrictRatingsMVP.Add(new DistrictRatingMVP
                    {
                        UserId = dto.UserId,
                        DistrictId = dto.DistrictId,
                        CriterionId = item.CriterionId,
                        Stars = item.Stars,
                        Comment = dto.Comment,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("BulkRatingSubmitted", language)
            };
        }


        public async Task<ResponseDto<List<DistrictCriterionWithUserRatingDto>>> GetCriteriaWithUserRatingsAsync(int districtId, string userId, string language)
        {
            var criteria = await _context.DistrictRatingCriteria
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .Select(c => new DistrictCriterionWithUserRatingDto
                {
                    CriterionId = c.Id,
                    CriterionName = language.ToLower() == "ar" ? c.NameAr : c.NameEn,
                    UserRating = null // سيتم تعبئته لاحقًا إذا كان موجود
                })
                .ToListAsync();

            // جلب تقييمات المستخدم لهذا الحي
            var userRatings = await _context.DistrictRatings
                .Where(r => r.UserId == userId && r.DistrictId == districtId)
                .ToListAsync();

            // تعبئة تقييمات المستخدم
            foreach (var item in criteria)
            {
                var userRating = userRatings.FirstOrDefault(r => r.CriterionId == item.CriterionId);
                if (userRating != null)
                {
                    item.UserRating = userRating.Stars;
                }
            }

            return new ResponseDto<List<DistrictCriterionWithUserRatingDto>>
            {
                IsSuccess = true,
                Data = criteria
            };
        }


        public async Task<ResponseDto<object>> SubmitRatingAsync(string userId, CreateDistrictRatingDto dto)
        {
            if (dto.Stars < 1 || dto.Stars > 5)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Rating must be between 1 and 5."
                };
            }

            var existing = await _context.DistrictRatings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.DistrictId == dto.DistrictId && r.CriterionId == dto.CriterionId);

            if (existing != null)
            {
                existing.Stars = dto.Stars;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                _context.DistrictRatings.Add(new DistrictRating
                {
                    UserId = userId,
                    DistrictId = dto.DistrictId,
                    CriterionId = dto.CriterionId,
                    Stars = dto.Stars,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return new ResponseDto<object> { IsSuccess = true, Message = "Rating submitted." };
        }

        public async Task<ResponseDto<List<DistrictRatingSummaryDto>>> GetDistrictRatingsAsync(int districtId, string language)
        {
            var summaries = await _context.DistrictRatingCriteria
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .GroupJoin(
                    _context.DistrictRatings.Where(r => r.DistrictId == districtId),
                    c => c.Id,
                    r => r.CriterionId,
                    (criterion, ratings) => new DistrictRatingSummaryDto
                    {
                        CriterionId = criterion.Id,
                        CriterionName = language.ToLower() == "ar" ? criterion.NameAr : criterion.NameEn,
                        AverageStars = ratings.Any()
                            ? Math.Clamp(Convert.ToInt32(Math.Round(ratings.Average(x => x.Stars), MidpointRounding.AwayFromZero)), 1, 5)
                            : 0,
                        TotalRatings = ratings.Count()
                    })
                .ToListAsync();

            return new ResponseDto<List<DistrictRatingSummaryDto>>
            {
                IsSuccess = true,
                Data = summaries
            };
        }


        public async Task<ResponseDto<DistrictOverallRatingDto>> GetDistrictOverallRatingAsync(int districtId)
        {
            var userRatings = await _context.DistrictRatings
                .Where(r => r.DistrictId == districtId)
                .GroupBy(r => r.UserId)
                .Select(g => g.Average(r => r.Stars))
                .ToListAsync();

            var totalUsers = userRatings.Count;

            var overall = totalUsers > 0
                ? (int)Math.Round(userRatings.Average(), MidpointRounding.AwayFromZero)
                : 0;

            return new ResponseDto<DistrictOverallRatingDto>
            {
                IsSuccess = true,
                Data = new DistrictOverallRatingDto
                {
                    OverallRating = overall,
                    TotalUsersRated = totalUsers
                },
                Message = totalUsers == 0 ? "No ratings found for this district." : null
            };
        }


    }
}


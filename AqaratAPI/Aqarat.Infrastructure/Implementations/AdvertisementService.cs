using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.FileStorage;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Infrastructure.Implementations
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly ApplicationDbContext _context;
        private readonly AdvertisementStorageService _storageService;
        private readonly ISettingService _settingService;


        public AdvertisementService(ApplicationDbContext context, AdvertisementStorageService storageService, ISettingService settingService)
        {
            _context = context;
            _storageService = storageService;
            _settingService = settingService;
        }

        public async Task<ResponseDto<bool>> UpdateAdvertisementAsync(AdvertisementUpdateDto dto, IFormFile? imageFile)
        {
            var ad = await _context.Advertisements.FirstOrDefaultAsync(a => a.Id == dto.Id);
            if (ad == null)
            {
                return new ResponseDto<bool> { IsSuccess = false, Message = "Advertisement not found." };
            }

            // تحديث الحقول الأساسية
            ad.Position = dto.Position;
            ad.ClickUrl = dto.ClickUrl;
            ad.DurationInDays = dto.DurationInDays;

            // ⚠️ الأفضل توحّد التخزين على UTC
            ad.StartDate = DateTimeHelper.ConvertSaudiToUtc(dto.StartDate);

            ad.IsActive = dto.IsActive;
            ad.IsVerified = dto.IsVerified;
            ad.IsDeleted = dto.IsDeleted;

            // استبدال الصورة لو أُرفِقت
            if (imageFile is not null && imageFile.Length > 0)
            {
                // احذف القديمة (إن وُجدت)
                if (!string.IsNullOrWhiteSpace(ad.ImageFileName))
                {
                    _storageService.DeleteAdvertisementImage(ad.ImageFileName);
                }

                // احفظ الجديدة (اسم ملف فريد/معرّف الإعلان)
                var newFileName = await _storageService.SaveAdvertisementImageAsync(imageFile, ad.Id.ToString());
                ad.ImageFileName = newFileName;
            }

            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "تم التحديث بنجاح",
                StatusCode = 200
            };
        }



        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetApprovedAdvertisementsStatusAsync(string userId, string language)
        {
            var now = DateTime.UtcNow;

            var ads = await _context.Advertisements
                .Where(ad => ad.UserId == userId && (byte)ad.ReviewStatus == AppConstants.ApprovedStatusId)
                .OrderByDescending(ad => ad.StartDate)
                .ToListAsync();

            var result = ads.Select(ad => new AdvertisementStatusDto
            {
                Id = ad.Id,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName,
                ClickUrl = ad.ClickUrl,
                PositionName = GetPositionName(ad.Position, language),
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                EndDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate.AddDays(ad.DurationInDays)),
                RemainingTime = GetRemainingTime(ad.StartDate.AddDays(ad.DurationInDays), language)
            }).ToList();

            return new ResponseDto<List<AdvertisementStatusDto>>
            {
                IsSuccess = true,
                Data = result
            };
        }

        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetUnderReviewAdvertisementsStatusAsync(string userId, string language)
        {
            var ads = await _context.Advertisements
                .Where(ad => ad.UserId == userId && ad.ReviewStatus == AppConstants.UnderReviewStatusId)
                .OrderByDescending(ad => ad.CreatedAt)
                .ToListAsync();

            var result = ads.Select(ad => new AdvertisementStatusDto
            {
                Id = ad.Id,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName,
                ClickUrl = ad.ClickUrl,
                PositionName = GetPositionName(ad.Position, language),
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                EndDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate.AddDays(ad.DurationInDays)),
                RemainingTime = GetRemainingTime(ad.StartDate.AddDays(ad.DurationInDays), language)
            }).ToList();

            return new ResponseDto<List<AdvertisementStatusDto>>
            {
                IsSuccess = true,
                Data = result
            };
        }

        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetRejectedAdvertisementsStatusAsync(string userId, string language)
        {
            var ads = await _context.Advertisements
                .Where(ad => ad.UserId == userId && (byte)ad.ReviewStatus == AppConstants.RejectedStatusId)
                .OrderByDescending(ad => ad.CreatedAt)
                .ToListAsync();

            var result = ads.Select(ad => new AdvertisementStatusDto
            {
                Id = ad.Id,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName,
                ClickUrl = ad.ClickUrl,
                PositionName = GetPositionName(ad.Position, language),
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                EndDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate.AddDays(ad.DurationInDays)),
                RemainingTime = GetRemainingTime(ad.StartDate.AddDays(ad.DurationInDays), language)
            }).ToList();

            return new ResponseDto<List<AdvertisementStatusDto>>
            {
                IsSuccess = true,
                Data = result
            };
        }

        // ✅ Helper methods (can be private in the service)
        private string GetPositionName(byte position, string language)
        {
            return position switch
            {
                1 => language.ToLower() == "ar" ? "أعلى التطبيق" : "Top of App",
                2 => language.ToLower() == "ar" ? "أسفل التطبيق" : "Bottom of App",
                _ => ""
            };
        }

        private string GetRemainingTime(DateTime endDateUtc, string language)
        {
            var now = DateTime.UtcNow;
            var diff = endDateUtc - now;

            if (diff.TotalDays <= 0)
                return language.ToLower() == "ar" ? "انتهى" : "Expired";

            int days = (int)Math.Ceiling(diff.TotalDays);
            return language.ToLower() == "ar" ? $"{days} يوم/أيام" : $"{days} day(s)";
        }


        private ResponseDto<List<AdvertisementStatusDto>> BuildStatusResponse(List<Advertisement> ads)
        {
            var now = DateTimeHelper.NowSaudi();

            var list = ads.Select(a =>
            {
                var endDate = a.StartDate.AddDays(a.DurationInDays);
                var remaining = endDate > now ? $"{(endDate - now).Days} day(s)" : "Expired";

                return new AdvertisementStatusDto
                {
                    Id = a.Id,
                    Position = a.Position,
                    PositionName = a.Position == 1 ? "Top" : "Bottom",
                    StartDate = DateTimeHelper.ConvertUtcToSaudi(a.StartDate),
                    EndDate = DateTimeHelper.ConvertUtcToSaudi(endDate),
                    RemainingTime = remaining
                };
            }).ToList();

            return new ResponseDto<List<AdvertisementStatusDto>>
            {
                IsSuccess = true,
                Data = list
            };
        }


        public async Task<ResponseDto<List<AdvertisementDto>>> GetTopAdvertisementsAsync()
        {
            var topAds = await _context.Advertisements
                .Where(ad => ad.Position == 1 && ad.IsActive && !ad.IsDeleted && ad.IsVerified)
                .OrderByDescending(ad => ad.CreatedAt)
                .Take(6)
                .ToListAsync();

            var dtos = topAds.Select(ad => new AdvertisementDto
            {
                Id = ad.Id,
                UserId = ad.UserId,
                Position = ad.Position,
                ImageFileName = AppUrlHelper.GetAdImageUrl(ad.ImageFileName),
                ClickUrl = ad.ClickUrl,
                DurationInDays = ad.DurationInDays,
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                CreatedAt = ad.CreatedAt
            }).ToList();

            return new ResponseDto<List<AdvertisementDto>>
            {
                IsSuccess = true,
                Data = dtos
            };
        }

        public async Task<ResponseDto<List<AdvertisementDto>>> GetBottomAdvertisementsAsync()
        {
            var bottomAds = await _context.Advertisements
                .Where(ad => ad.Position == 2 && ad.IsActive && !ad.IsDeleted && ad.IsVerified)
                .OrderByDescending(ad => ad.CreatedAt)
                .Take(6)
                .ToListAsync();

            var dtos = bottomAds.Select(ad => new AdvertisementDto
            {
                Id = ad.Id,
                UserId = ad.UserId,
                Position = ad.Position,
                ImageFileName = AppUrlHelper.GetAdImageUrl(ad.ImageFileName),
                ClickUrl = ad.ClickUrl,
                DurationInDays = ad.DurationInDays,
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                CreatedAt = ad.CreatedAt
            }).ToList();

            return new ResponseDto<List<AdvertisementDto>>
            {
                IsSuccess = true,
                Data = dtos
            };
        }


        public async Task<ResponseDto<int>> GetAdvertisementPricePerDayAsync()
        {
            try
            {
                var pricePerDay = await _settingService.GetSettingValueAsIntAsync("AdPricePerDay");

                return new ResponseDto<int>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Data = pricePerDay
                };
            }
            catch
            {
                return new ResponseDto<int>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Failed to retrieve advertisement price."
                };
            }
        }


        public async Task<ResponseDto<List<AdvertisementDto>>> GetUserAdvertisementsAsync(string userId)
        {
            var advertisements = await _context.Advertisements
                .Where(ad => ad.UserId == userId)
                .ToListAsync();

            var resultDtos = advertisements.Select(ad => new AdvertisementDto
            {
                Id = ad.Id,
                UserId = ad.UserId,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName, // ✅ Ensure filename is stored
                ClickUrl = ad.ClickUrl,
                DurationInDays = ad.DurationInDays,
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                CreatedAt = ad.CreatedAt
            }).ToList();

            return new ResponseDto<List<AdvertisementDto>>
            {
                IsSuccess = true,
                Data = resultDtos
            };
        }


        public async Task<ResponseDto<AdvertisementDto>> CreateAdvertisementAsync(CreateAdvertisementDto requestDto, IFormFile? imageFile)
        {
            var advertisement = new Advertisement
            {
                UserId = requestDto.UserId,
                Position = requestDto.Position,
                StartDate = DateTimeHelper.ConvertSaudiToUtc(requestDto.StartDate), //  تحويل التاريخ إلى UTC
                DurationInDays = requestDto.DurationInDays,
                ClickUrl = requestDto.ClickUrl
            };

            _context.Advertisements.Add(advertisement);
            await _context.SaveChangesAsync();

            // ✅ Save the image file if provided
            if (imageFile != null)
            {
                advertisement.ImageFileName = await _storageService.SaveAdvertisementImageAsync(imageFile, advertisement.Id.ToString());
                await _context.SaveChangesAsync();
            }

            return new ResponseDto<AdvertisementDto>
            {
                IsSuccess = true,
                Message = "Advertisement created successfully",
                Data = new AdvertisementDto
                {
                    Id = advertisement.Id,
                    UserId = advertisement.UserId,
                    Position = advertisement.Position,
                    StartDate = advertisement.StartDate,
                    DurationInDays = advertisement.DurationInDays,
                    ClickUrl = advertisement.ClickUrl,
                    ImageFileName = advertisement.ImageFileName // ✅ Store only the file name
                }
            };
        }


        public async Task<ResponseDto<List<AdvertisementDto>>> GetPendingAdvertisementsAsync()
        {
            var pending = await _context.Advertisements
                .AsNoTracking()
                .Where(ad => !ad.IsDeleted && (!ad.IsActive || !ad.IsVerified))
                .OrderByDescending(ad => ad.CreatedAt)
                .Select(ad => new AdvertisementDto
                {
                    Id = ad.Id,
                    UserId = ad.UserId,
                    Position = ad.Position,
                    ImageFileName = ad.ImageFileName ?? string.Empty,
                    ClickUrl = ad.ClickUrl,
                    DurationInDays = ad.DurationInDays,
                    StartDate = ad.StartDate,   // نحوله بعدين
                    CreatedAt = ad.CreatedAt,
                    IsActive = ad.IsActive,
                    IsVerified = ad.IsVerified,
                    IsDeleted = ad.IsDeleted
                })
                .ToListAsync();

            // تحويل المنطقة الزمنية بعد الجلب
            foreach (var dto in pending)
            {
                dto.StartDate = DateTimeHelper.ConvertUtcToSaudi(dto.StartDate);
            }

            return new ResponseDto<List<AdvertisementDto>>
            {
                IsSuccess = true,
                Data = pending
            };
        }



        public async Task<ResponseDto<List<AdvertisementDto>>> GetAllAdvertisementsAsync()
        {
            var advertisements = await _context.Advertisements
                .Include(ad => ad.User)
                .ToListAsync();

            var resultDtos = advertisements.Select(ad => new AdvertisementDto
            {
                Id = ad.Id,
                UserId = ad.UserId,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName, // ✅ Fix
                ClickUrl = ad.ClickUrl,
                DurationInDays = ad.DurationInDays,
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                CreatedAt = ad.CreatedAt,
                IsActive = ad.IsActive,
                IsVerified = ad.IsVerified,
                IsDeleted = ad.IsDeleted

            }).ToList();

            return new ResponseDto<List<AdvertisementDto>>
            {
                IsSuccess = true,
                Data = resultDtos
            };
        }

        public async Task<ResponseDto<AdvertisementDto>> GetAdvertisementByIdAsync(long id)
        {
            var ad = await _context.Advertisements
                .Include(ad => ad.User)
                .FirstOrDefaultAsync(ad => ad.Id == id);

            if (ad == null)
            {
                return new ResponseDto<AdvertisementDto>
                {
                    IsSuccess = false,
                    Message = "Advertisement not found."
                };
            }

            var resultDto = new AdvertisementDto
            {
                Id = ad.Id,
                UserId = ad.UserId,
                Position = ad.Position,
                ImageFileName = ad.ImageFileName, // ✅ Fix
                ClickUrl = ad.ClickUrl,
                DurationInDays = ad.DurationInDays,
                StartDate = DateTimeHelper.ConvertUtcToSaudi(ad.StartDate),
                CreatedAt = ad.CreatedAt
            };

            return new ResponseDto<AdvertisementDto>
            {
                IsSuccess = true,
                Data = resultDto
            };
        }

        public async Task<ResponseDto<object>> DeleteAdvertisementAsync(long id)
        {
            var ad = await _context.Advertisements.FindAsync(id);
            if (ad == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Advertisement not found."
                };
            }

            // 🔹 Delete the image file
            var imageDeleted = _storageService.DeleteAdvertisementImage(ad.ImageFileName); // ✅ Fix
            if (!imageDeleted)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Failed to delete advertisement image."
                };
            }

            _context.Advertisements.Remove(ad);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "Advertisement deleted successfully."
            };
        }
    }
}
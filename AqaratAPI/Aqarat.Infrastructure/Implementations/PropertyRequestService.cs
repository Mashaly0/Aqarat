using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Infrastructure.Implementations
{
    public class PropertyRequestService : IPropertyRequestService
    {


        private readonly ApplicationDbContext _context;
        private readonly ISettingService _settingService;



        public PropertyRequestService(ApplicationDbContext context, ISettingService settingService)
        {
            _context = context;
            _settingService = settingService;

        }


        private string GetPriceText(PropertyRequest r, bool isArabic)
        {
            var parts = new List<string>();

            if (r.Purpose == 2) // شراء
            {
                var min = r.MinPurchasePrice.HasValue && r.MinPurchasePrice.Value > 0 ? r.MinPurchasePrice.Value : (decimal?)null;
                var max = r.MaxPurchasePrice.HasValue && r.MaxPurchasePrice.Value > 0 ? r.MaxPurchasePrice.Value : (decimal?)null;

                if (min.HasValue || max.HasValue)
                {
                    if (min.HasValue && max.HasValue)
                        parts.Add(isArabic
                            ? $"من {min.Value:N0} إلى {max.Value:N0} ريال"
                            : $"From {min.Value:N0} to {max.Value:N0} SAR");
                    else if (min.HasValue)
                        parts.Add(isArabic
                            ? $"ابتداءً من {min.Value:N0} ريال"
                            : $"Starting from {min.Value:N0} SAR");
                    else if (max.HasValue)
                        parts.Add(isArabic
                            ? $"حتى {max.Value:N0} ريال"
                            : $"Up to {max.Value:N0} SAR");
                }
            }

            // إيجار
            var monthlyMin = r.MinMonthlyRent.HasValue && r.MinMonthlyRent.Value > 0 ? r.MinMonthlyRent.Value : (decimal?)null;
            var monthlyMax = r.MaxMonthlyRent.HasValue && r.MaxMonthlyRent.Value > 0 ? r.MaxMonthlyRent.Value : (decimal?)null;

            var yearlyMin = r.MinYearlyRent.HasValue && r.MinYearlyRent.Value > 0 ? r.MinYearlyRent.Value : (decimal?)null;
            var yearlyMax = r.MaxYearlyRent.HasValue && r.MaxYearlyRent.Value > 0 ? r.MaxYearlyRent.Value : (decimal?)null;

            if (monthlyMin.HasValue || monthlyMax.HasValue)
            {
                if (monthlyMin.HasValue && monthlyMax.HasValue)
                    parts.Add(isArabic
                        ? $"من {monthlyMin.Value:N0} إلى {monthlyMax.Value:N0} ريال شهريًا"
                        : $"From {monthlyMin.Value:N0} to {monthlyMax.Value:N0} SAR/month");
                else if (monthlyMin.HasValue)
                    parts.Add(isArabic
                        ? $"ابتداءً من {monthlyMin.Value:N0} ريال شهريًا"
                        : $"Starting from {monthlyMin.Value:N0} SAR/month");
                else if (monthlyMax.HasValue)
                    parts.Add(isArabic
                        ? $"حتى {monthlyMax.Value:N0} ريال شهريًا"
                        : $"Up to {monthlyMax.Value:N0} SAR/month");
            }

            if (yearlyMin.HasValue || yearlyMax.HasValue)
            {
                if (yearlyMin.HasValue && yearlyMax.HasValue)
                    parts.Add(isArabic
                        ? $"من {yearlyMin.Value:N0} إلى {yearlyMax.Value:N0} ريال سنويًا"
                        : $"From {yearlyMin.Value:N0} to {yearlyMax.Value:N0} SAR/year");
                else if (yearlyMin.HasValue)
                    parts.Add(isArabic
                        ? $"ابتداءً من {yearlyMin.Value:N0} ريال سنويًا"
                        : $"Starting from {yearlyMin.Value:N0} SAR/year");
                else if (yearlyMax.HasValue)
                    parts.Add(isArabic
                        ? $"حتى {yearlyMax.Value:N0} ريال سنويًا"
                        : $"Up to {yearlyMax.Value:N0} SAR/year");
            }

            if (parts.Count == 0)
            {
                return isArabic ? "غير محدد" : "Not specified";
            }

            return string.Join(" | ", parts);
        }




        public async Task<ResponseDto<PropertyRequestDto>> GetRequestDtoByIdAsync(long requestId, string language)
        {
            var request = await _context.PropertyRequests
                .Include(r => r.City)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType)
                .Include(r => r.Districts)
                    .ThenInclude(d => d.District)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == requestId && !r.IsDeleted);

            if (request == null)
            {
                return new ResponseDto<PropertyRequestDto>
                {
                    IsSuccess = false,
                    Message = "Request not found"
                };
            }

            var dto = new PropertyRequestDto
            {
                Id = request.Id,
                UserId = request.UserId,
                Purpose = request.Purpose,
                FirstName = request.User.FirstName,
                LastName = request.User.LastName,
                MinMonthlyRent = request.MinMonthlyRent,
                MaxMonthlyRent = request.MaxMonthlyRent,
                MinYearlyRent = request.MinYearlyRent,
                MaxYearlyRent = request.MaxYearlyRent,
                MinPurchasePrice = request.MinPurchasePrice,
                MaxPurchasePrice = request.MaxPurchasePrice,
                PurchasePaymentType = request.PurchasePaymentType,
                RequiredArea = request.RequiredArea,
                PropertyCategoryId = request.PropertyCategoryId,
                PropertyCategoryName = language == "ar" ? request.PropertyCategory.PropertyCategoryNameAr : request.PropertyCategory.PropertyCategoryNameEn,
                PropertyTypeId = request.PropertyTypeId,
                PropertyTypeName = language == "ar" ? request.PropertyType.PropertyTypeNameAr : request.PropertyType.PropertyTypeNameEn,
                CityId = request.CityId,
                CityName = language == "ar" ? request.City.CityNameAr : request.City.CityNameEn,
                DistrictIds = request.Districts.Select(d => d.DistrictId).ToList(),
                DistrictNames = request.Districts.Select(d => language == "ar" ? d.District.DistrictNameAr : d.District.DistrictNameEn).ToList(),
                IsFeatured = request.IsFeatured,
                AdditionalDetails = request.AdditionalDetails,
                ContactPhoneNumber = request.ContactPhoneNumber,
                WhatsAppNumber = request.WhatsAppNumber,
                Status = request.Status,
                CreatedAt = request.CreatedAt,
                IsClosed = request.IsClosed
            };

            return new ResponseDto<PropertyRequestDto>
            {
                IsSuccess = true,
                Data = dto
            };
        }


        public async Task<ResponseDto<PropertyRequestDto>> EditRequestAsync(PropertyRequestDto dto)
        {
            var request = await _context.PropertyRequests
                .Include(r => r.Districts)
                .FirstOrDefaultAsync(r => r.Id == dto.Id && !r.IsDeleted);

            if (request == null)
            {
                return new ResponseDto<PropertyRequestDto>
                {
                    IsSuccess = false,
                    Message = "Request not found"
                };
            }

            // تحديث الحقول
            request.Purpose = dto.Purpose;
            request.MinMonthlyRent = dto.MinMonthlyRent;
            request.MaxMonthlyRent = dto.MaxMonthlyRent;
            request.MinYearlyRent = dto.MinYearlyRent;
            request.MaxYearlyRent = dto.MaxYearlyRent;
            request.MinPurchasePrice = dto.MinPurchasePrice;
            request.MaxPurchasePrice = dto.MaxPurchasePrice;
            request.PurchasePaymentType = dto.PurchasePaymentType;
            request.RequiredArea = dto.RequiredArea;
            request.PropertyCategoryId = dto.PropertyCategoryId;
            request.PropertyTypeId = dto.PropertyTypeId;
            request.CityId = dto.CityId;
            request.IsFeatured = dto.IsFeatured;
            request.AdditionalDetails = dto.AdditionalDetails;
            request.ContactPhoneNumber = dto.ContactPhoneNumber;
            request.WhatsAppNumber = dto.WhatsAppNumber;
            request.Status = dto.Status;
            request.IsClosed = dto.IsClosed;

            // حذف الأحياء القديمة
            _context.PropertyRequestDistricts.RemoveRange(request.Districts);

            // إضافة الأحياء الجديدة
            var districts = dto.DistrictIds.Select(districtId => new PropertyRequestDistrict
            {
                RequestId = request.Id,
                DistrictId = districtId
            }).ToList();

            await _context.PropertyRequestDistricts.AddRangeAsync(districts);

            await _context.SaveChangesAsync();

            return new ResponseDto<PropertyRequestDto>
            {
                IsSuccess = true,
                Message = "Property request updated successfully",
                Data = dto
            };
        }


        public async Task<ResponseDto<int>> GetPropertyRequestPriceAsync()
        {
            try
            {
                var price = await _settingService.GetSettingValueAsIntAsync("PropertyRequestPrice");

                return new ResponseDto<int>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Data = price
                };
            }
            catch
            {
                return new ResponseDto<int>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Failed to retrieve property request price."
                };
            }
        }


        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsByUserAndStatusAsync(string userId, byte status, string language)
        {
            var requests = await _context.PropertyRequests
                .Where(r => !r.IsDeleted && !r.IsClosed && r.Status == status && r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Include(r => r.City)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType)
                .Include(r => r.Districts)
                .ThenInclude(d => d.District)
                .ToListAsync();

            var summaries = requests.Select(r =>
            {
                var isArabic = language.ToLower() == "ar";

                var cityName = isArabic ? r.City.CityNameAr : r.City.CityNameEn;
                var categoryName = isArabic ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn;
                var typeName = isArabic ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn;
                var districtNames = r.Districts.Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn);

                string title = r.Purpose == 1
                    ? (isArabic ? $"استئجار {typeName} {categoryName}" : $"Rent {typeName} {categoryName}")
                    : (isArabic ? $"شراء {typeName} {categoryName}" : $"Buy {typeName} {categoryName}");

                string address = $"{cityName} - {string.Join(", ", districtNames)}";

                string? priceText = GetPriceText(r, isArabic);

                string paymentType = r.PurchasePaymentType switch
                {
                    1 => isArabic ? "نقدي" : "Cash",
                    2 => isArabic ? "تمويل عقاري" : "Mortgage",
                    3 => isArabic ? "نقدي + تمويل عقاري" : "Cash + Mortgage",
                    _ => isArabic ? "غير معروف" : "Unknown"
                };

                return new PropertyRequestSummaryDto
                {
                    Id = r.Id,
                    Title = title,
                    Address = address,
                    Area = r.RequiredArea,
                    Price = priceText,
                    PaymentType = paymentType,
                    MinMonthlyRent = r.MinMonthlyRent,
                    MaxMonthlyRent = r.MaxMonthlyRent,
                    MinYearlyRent = r.MinYearlyRent,
                    MaxYearlyRent = r.MaxYearlyRent,
                    MinPurchasePrice = r.MinPurchasePrice,
                    MaxPurchasePrice = r.MaxPurchasePrice
                };
            }).ToList();

            return new ResponseDto<List<PropertyRequestSummaryDto>>
            {
                IsSuccess = true,
                Data = summaries
            };
        }


        public async Task<ResponseDto<PropertyRequestDetailsDto>> GetRequestDetailsAsync(long requestId, string language)
        {
            var request = await _context.PropertyRequests
                .Include(r => r.City)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType)
                .Include(r => r.Districts)
                    .ThenInclude(d => d.District)
                .FirstOrDefaultAsync(r => r.Id == requestId && !r.IsDeleted);

            if (request == null)
            {
                return new ResponseDto<PropertyRequestDetailsDto>
                {
                    IsSuccess = false,
                    Message = "Request not found"
                };
            }

            var isArabic = language.ToLower() == "ar";
            var cityName = isArabic ? request.City.CityNameAr : request.City.CityNameEn;
            var categoryName = isArabic ? request.PropertyCategory.PropertyCategoryNameAr : request.PropertyCategory.PropertyCategoryNameEn;
            var typeName = isArabic ? request.PropertyType.PropertyTypeNameAr : request.PropertyType.PropertyTypeNameEn;
            var districts = request.Districts.Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn).ToList();

            var title = request.Purpose == 2
                ? (isArabic ? $"شراء {typeName} {categoryName}" : $"Buy {typeName} {categoryName}")
                : (isArabic ? $"استئجار {typeName} {categoryName}" : $"Rent {typeName} {categoryName}");

            string? priceText = GetPriceText(request, isArabic);


            string? areaText = request.RequiredArea.HasValue ? $"{request.RequiredArea.Value} م²" : null;

            string paymentType = request.PurchasePaymentType switch
            {
                1 => isArabic ? "نقدي" : "Cash",
                2 => isArabic ? "تمويل عقاري" : "Mortgage",
                3 => isArabic ? "نقدي + تمويل عقاري" : "Cash + Mortgage",
                _ => isArabic ? "غير معروف" : "Unknown"
            };

            var dto = new PropertyRequestDetailsDto
            {
                Title = title,
                Price = priceText,
                PaymentType = paymentType,
                Area = areaText,
                City = cityName,
                Districts = districts,
                AdditionalDetails = request.AdditionalDetails,
            };

            return new ResponseDto<PropertyRequestDetailsDto>
            {
                IsSuccess = true,
                Data = dto
            };
        }


        private string? GetFallbackRentPriceText(PropertyRequest request, bool isArabic)
        {
            var minYearly = request.MinYearlyRent.HasValue && request.MinYearlyRent.Value > 0 ? request.MinYearlyRent.Value : (decimal?)null;
            var maxYearly = request.MaxYearlyRent.HasValue && request.MaxYearlyRent.Value > 0 ? request.MaxYearlyRent.Value : (decimal?)null;

            if (minYearly.HasValue || maxYearly.HasValue)
            {
                if (minYearly.HasValue && maxYearly.HasValue)
                    return isArabic
                        ? $"من {minYearly.Value:N0} إلى {maxYearly.Value:N0} ريال سنويًا"
                        : $"From {minYearly.Value:N0} to {maxYearly.Value:N0} SAR/year";
                else if (minYearly.HasValue)
                    return isArabic
                        ? $"ابتداءً من {minYearly.Value:N0} ريال سنويًا"
                        : $"Starting from {minYearly.Value:N0} SAR/year";
                else if (maxYearly.HasValue)
                    return isArabic
                        ? $"حتى {maxYearly.Value:N0} ريال سنويًا"
                        : $"Up to {maxYearly.Value:N0} SAR/year";
            }

            var minMonthly = request.MinMonthlyRent.HasValue && request.MinMonthlyRent.Value > 0 ? request.MinMonthlyRent.Value : (decimal?)null;
            var maxMonthly = request.MaxMonthlyRent.HasValue && request.MaxMonthlyRent.Value > 0 ? request.MaxMonthlyRent.Value : (decimal?)null;

            if (minMonthly.HasValue || maxMonthly.HasValue)
            {
                if (minMonthly.HasValue && maxMonthly.HasValue)
                    return isArabic
                        ? $"من {minMonthly.Value:N0} إلى {maxMonthly.Value:N0} ريال شهريًا"
                        : $"From {minMonthly.Value:N0} to {maxMonthly.Value:N0} SAR/month";
                else if (minMonthly.HasValue)
                    return isArabic
                        ? $"ابتداءً من {minMonthly.Value:N0} ريال شهريًا"
                        : $"Starting from {minMonthly.Value:N0} SAR/month";
                else if (maxMonthly.HasValue)
                    return isArabic
                        ? $"حتى {maxMonthly.Value:N0} ريال شهريًا"
                        : $"Up to {maxMonthly.Value:N0} SAR/month";
            }

            return null;
        }


        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetAllPropertyRequestsForHomepageAsync(string language)
        {
            var requests = await _context.PropertyRequests
                .Where(r => !r.IsDeleted && !r.IsClosed && r.Status == AppConstants.ApprovedStatusId && r.IsFeatured)
                .OrderByDescending(r => r.CreatedAt)
                .Include(r => r.City)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType) // ✅ نضيف النوع هنا
                .Include(r => r.Districts)
                .ThenInclude(d => d.District)
                .ToListAsync();

            var summaries = requests.Select(r =>
            {
                var isArabic = language.ToLower() == "ar";

                var cityName = isArabic ? r.City.CityNameAr : r.City.CityNameEn;
                var categoryName = isArabic ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn;
                var typeName = isArabic ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn;
                var districtNames = r.Districts.Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn);

                string title = r.Purpose == 1
                    ? (isArabic ? $"استئجار {typeName} {categoryName}" : $"Rent {typeName} {categoryName}")
                    : (isArabic ? $"شراء {typeName} {categoryName}" : $"Buy {typeName} {categoryName}");

                string address = $"{cityName} - {string.Join(", ", districtNames)}";

                string? priceText = GetPriceText(r, isArabic);

                string paymentType = r.PurchasePaymentType switch
                {
                    1 => isArabic ? "نقدي" : "Cash",
                    2 => isArabic ? "تمويل عقاري" : "Mortgage",
                    3 => isArabic ? "نقدي + تمويل عقاري" : "Cash + Mortgage",
                    _ => isArabic ? "غير معروف" : "Unknown"
                };

                return new PropertyRequestSummaryDto
                {
                    Id = r.Id,
                    Title = title,
                    Address = address,
                    Area = r.RequiredArea,
                    Price = priceText,
                    PaymentType = paymentType,
                    MinMonthlyRent = r.MinMonthlyRent,
                    MaxMonthlyRent = r.MaxMonthlyRent,
                    MinYearlyRent = r.MinYearlyRent,
                    MaxYearlyRent = r.MaxYearlyRent,
                    MinPurchasePrice = r.MinPurchasePrice,
                    MaxPurchasePrice = r.MaxPurchasePrice
                };
            }).ToList();

            return new ResponseDto<List<PropertyRequestSummaryDto>>
            {
                IsSuccess = true,
                Data = summaries
            };
        }

        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsForHomepageAsync(string language)
        {
            var requests = await _context.PropertyRequests
                .Where(r => !r.IsDeleted && !r.IsClosed && r.Status == AppConstants.ApprovedStatusId && r.IsFeatured)
                .OrderByDescending(r => r.CreatedAt)
                .Include(r => r.City)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType) // ✅ نضيف النوع هنا
                .Include(r => r.Districts)
                .ThenInclude(d => d.District)
                .Take(10)
                .ToListAsync();

            var summaries = requests.Select(r =>
            {
                var isArabic = language.ToLower() == "ar";

                var cityName = isArabic ? r.City.CityNameAr : r.City.CityNameEn;
                var categoryName = isArabic ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn;
                var typeName = isArabic ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn;
                var districtNames = r.Districts.Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn);

                string title = r.Purpose == 1
                    ? (isArabic ? $"استئجار {typeName} {categoryName}" : $"Rent {typeName} {categoryName}")
                    : (isArabic ? $"شراء {typeName} {categoryName}" : $"Buy {typeName} {categoryName}");

                string address = $"{cityName} - {string.Join(", ", districtNames)}";

                string? priceText = GetPriceText(r, isArabic);

                string paymentType = r.PurchasePaymentType switch
                {
                    1 => isArabic ? "نقدي" : "Cash",
                    2 => isArabic ? "تمويل عقاري" : "Mortgage",
                    3 => isArabic ? "نقدي + تمويل عقاري" : "Cash + Mortgage",
                    _ => isArabic ? "" : ""
                };

                return new PropertyRequestSummaryDto
                {
                    Id = r.Id,
                    Purpose=r.Purpose,
                    Title = title,
                    Address = address,
                    Area = r.RequiredArea,
                    Price = priceText,
                    PaymentType = paymentType,
                    MinMonthlyRent = r.MinMonthlyRent,
                    MaxMonthlyRent = r.MaxMonthlyRent,
                    MinYearlyRent = r.MinYearlyRent,
                    MaxYearlyRent = r.MaxYearlyRent,
                    MinPurchasePrice = r.MinPurchasePrice,
                    MaxPurchasePrice = r.MaxPurchasePrice
                };
            }).ToList();

            return new ResponseDto<List<PropertyRequestSummaryDto>>
            {
                IsSuccess = true,
                Data = summaries
            };
        }




        public async Task<ResponseDto<PropertyRequestDto>> CreateRequestAsync(CreatePropertyRequestDto requestDto)
        {
            var request = new PropertyRequest
            {
                UserId = requestDto.UserId,
                Purpose = requestDto.Purpose,
                MinMonthlyRent = requestDto.MinMonthlyRent,
                MaxMonthlyRent = requestDto.MaxMonthlyRent,
                MinYearlyRent = requestDto.MinYearlyRent,
                MaxYearlyRent = requestDto.MaxYearlyRent,
                MinPurchasePrice = requestDto.MinPurchasePrice,
                MaxPurchasePrice = requestDto.MaxPurchasePrice,
                PurchasePaymentType = requestDto.PurchasePaymentType,
                RequiredArea = requestDto.RequiredArea,
                PropertyCategoryId = requestDto.PropertyCategoryId,
                PropertyTypeId = requestDto.PropertyTypeId,
                CityId = requestDto.CityId,
                IsFeatured = requestDto.IsFeatured,
                AdditionalDetails = requestDto.AdditionalDetails,
                ContactPhoneNumber = requestDto.ContactPhoneNumber, // 
                WhatsAppNumber = requestDto.WhatsAppNumber,         // 
                Status = AppConstants.UnderReviewStatusId // قيد المراجعة
            };

            _context.PropertyRequests.Add(request);
            await _context.SaveChangesAsync();

            var districts = requestDto.DistrictIds.Select(districtId => new PropertyRequestDistrict
            {
                RequestId = request.Id,
                DistrictId = districtId
            }).ToList();

            await _context.PropertyRequestDistricts.AddRangeAsync(districts);
            await _context.SaveChangesAsync();

            return new ResponseDto<PropertyRequestDto>
            {
                IsSuccess = true,
                Message = "Property request created successfully",
                Data = new PropertyRequestDto
                {
                    Id = request.Id,
                    UserId = request.UserId,
                    Purpose = request.Purpose,
                    MinMonthlyRent = request.MinMonthlyRent,
                    MaxMonthlyRent = request.MaxMonthlyRent,
                    MinYearlyRent = request.MinYearlyRent,
                    MaxYearlyRent = request.MaxYearlyRent,
                    MinPurchasePrice = request.MinPurchasePrice,
                    MaxPurchasePrice = request.MaxPurchasePrice,
                    PurchasePaymentType = request.PurchasePaymentType,
                    RequiredArea = request.RequiredArea,
                    PropertyCategoryId = request.PropertyCategoryId,
                    PropertyTypeId = request.PropertyTypeId,
                    CityId = request.CityId,
                    DistrictIds = requestDto.DistrictIds,
                    IsFeatured = request.IsFeatured,
                    AdditionalDetails = request.AdditionalDetails,
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    IsClosed = request.IsClosed
                }
            };
        }

        public async Task<ResponseDto<object>> CreateResponseAsync(CreateResponseDto responseDto)
        {
            var response = new PropertyRequestResponse
            {
                RequestId = responseDto.RequestId,
                AgentId = responseDto.AgentId,
                ProposedPrice = responseDto.ProposedPrice,
                Message = responseDto.Message,
                Status = AppConstants.UnderReviewStatusId // قيد المراجعة
            };

            _context.PropertyRequestResponses.Add(response);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "Response submitted successfully"
            };
        }

        public async Task<ResponseDto<List<PropertyRequestDto>>> GetUserRequestsAsync(string userId, string language = "en")
        {
            var requests = await _context.PropertyRequests
                .Where(pr => pr.UserId == userId && !pr.IsDeleted)
                .Include(pr => pr.City)
                .Include(pr => pr.PropertyCategory)
                .Include(pr => pr.PropertyType)
                .Include(pr => pr.Districts)
                    .ThenInclude(d => d.District)
                .ToListAsync();

            var requestDtos = requests.Select(pr => new PropertyRequestDto
            {
                Id = pr.Id,
                UserId = pr.UserId,
                Purpose = pr.Purpose,
                MinMonthlyRent = pr.MinMonthlyRent,
                MaxMonthlyRent = pr.MaxMonthlyRent,
                MinYearlyRent = pr.MinYearlyRent,
                MaxYearlyRent = pr.MaxYearlyRent,
                MinPurchasePrice = pr.MinPurchasePrice,
                MaxPurchasePrice = pr.MaxPurchasePrice,
                PurchasePaymentType = pr.PurchasePaymentType,
                RequiredArea = pr.RequiredArea,
                PropertyCategoryId = pr.PropertyCategoryId,
                PropertyCategoryName = language == "ar" ? pr.PropertyCategory.PropertyCategoryNameAr : pr.PropertyCategory.PropertyCategoryNameEn,
                PropertyTypeId = pr.PropertyTypeId,
                PropertyTypeName = language == "ar" ? pr.PropertyType.PropertyTypeNameAr : pr.PropertyType.PropertyTypeNameEn,
                CityId = pr.CityId,
                CityName = language == "ar" ? pr.City.CityNameAr : pr.City.CityNameEn,
                DistrictIds = pr.Districts.Select(d => d.DistrictId).ToList(),
                DistrictNames = pr.Districts.Select(d => language == "ar" ? d.District.DistrictNameAr : d.District.DistrictNameEn).ToList(),
                IsFeatured = pr.IsFeatured,
                AdditionalDetails = pr.AdditionalDetails,
                Status = pr.Status,
                CreatedAt = pr.CreatedAt,
                IsClosed = pr.IsClosed
            }).ToList();

            return new ResponseDto<List<PropertyRequestDto>>
            {
                IsSuccess = true,
                Data = requestDtos
            };
        }


        public async Task<ResponseDto<List<PropertyRequestResponseDto>>> GetRequestResponsesAsync(long requestId, string language)
        {
            var responses = await _context.PropertyRequestResponses
                .Where(prr => prr.RequestId == requestId)
                .Include(prr => prr.Agent)
                .ToListAsync();

            var responseDtos = responses.Select(prr => new PropertyRequestResponseDto
            {
                Id = prr.Id,
                RequestId = prr.RequestId,
                AgentId = prr.AgentId,
                ProposedPrice = prr.ProposedPrice,
                Message = prr.Message,
                Status = prr.Status,
                CreatedAt = prr.CreatedAt
            }).ToList();

            return new ResponseDto<List<PropertyRequestResponseDto>>
            {
                IsSuccess = true,
                Data = responseDtos
            };
        }


        public async Task<ResponseDto<List<PropertyRequestDto>>> GetAllRequestsAsync(string language)
        {
            var requests = await _context.PropertyRequests
                .Where(r => !r.IsDeleted)
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType)
                .Include(r => r.City)
                .Include(r => r.Districts)
                    .ThenInclude(d => d.District)
                .ToListAsync();

            var response = requests.Select(r => new PropertyRequestDto
            {
                Id = r.Id,
                UserId = r.UserId,
                Purpose = r.Purpose,
                MinMonthlyRent = r.MinMonthlyRent,
                MaxMonthlyRent = r.MaxMonthlyRent,
                MinYearlyRent = r.MinYearlyRent,
                MaxYearlyRent = r.MaxYearlyRent,
                MinPurchasePrice = r.MinPurchasePrice,
                MaxPurchasePrice = r.MaxPurchasePrice,
                PurchasePaymentType = r.PurchasePaymentType,
                RequiredArea = r.RequiredArea,
                PropertyCategoryId = r.PropertyCategoryId,
                PropertyCategoryName = language == "ar" ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn,
                PropertyTypeId = r.PropertyTypeId,
                PropertyTypeName = language == "ar" ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn,
                CityId = r.CityId,
                CityName = language == "ar" ? r.City.CityNameAr : r.City.CityNameEn,
                DistrictIds = r.Districts.Select(d => d.DistrictId).ToList(),
                DistrictNames = r.Districts.Select(d => language == "ar" ? d.District.DistrictNameAr : d.District.DistrictNameEn).ToList(),
                IsFeatured = r.IsFeatured,
                AdditionalDetails = r.AdditionalDetails,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                IsClosed = r.IsClosed
            }).ToList();

            return new ResponseDto<List<PropertyRequestDto>>
            {
                IsSuccess = true,
                Data = response
            };
        }


        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsSummaryAsync(string language = "en")
        {
            var isArabic = language.ToLower() == "ar";

            var requests = await _context.PropertyRequests
                .Include(pr => pr.City)
                .Include(pr => pr.PropertyCategory)
                .Include(pr => pr.PropertyType)
                .Include(pr => pr.Districts)
                .ThenInclude(d => d.District)
                .ToListAsync();

            var requestSummaries = requests.Select(r =>
            {
                var cityName = isArabic ? r.City.CityNameAr : r.City.CityNameEn;
                var categoryName = isArabic ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn;
                var typeName = isArabic ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn;
                var districtNames = r.Districts.Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn);

                string title = isArabic
                    ? $"{categoryName} في {cityName}"
                    : $"{categoryName} in {cityName}";

                string address = $"{cityName} - {string.Join(", ", districtNames)}";

                string? priceText = GetPriceText(r, isArabic);

                string paymentType = GetPaymentTypeTranslation(r.PurchasePaymentType, language);

                return new PropertyRequestSummaryDto
                {
                    Id = r.Id,
                    Title = title,
                    Address = address,
                    Area = r.RequiredArea,
                    Price = priceText,
                    PaymentType = paymentType,
                    MinMonthlyRent = r.MinMonthlyRent,
                    MaxMonthlyRent = r.MaxMonthlyRent,
                    MinYearlyRent = r.MinYearlyRent,
                    MaxYearlyRent = r.MaxYearlyRent,
                    MinPurchasePrice = r.MinPurchasePrice,
                    MaxPurchasePrice = r.MaxPurchasePrice
                };
            }).ToList();

            return new ResponseDto<List<PropertyRequestSummaryDto>>
            {
                IsSuccess = true,
                Data = requestSummaries
            };
        }


        //  دالة لترجمة أنواع الدفع بناءً على اللغة
        private string GetPaymentTypeTranslation(byte paymentType, string language)
        {
            return paymentType switch
            {
                1 => language == "ar" ? "نقدي" : "Cash",
                2 => language == "ar" ? "تمويل عقاري" : "Mortgage",
                3 => language == "ar" ? "نقدي + تمويل عقاري" : "Cash + Mortgage",
                _ => language == "ar" ? "" : ""
            };
        }



    }
}

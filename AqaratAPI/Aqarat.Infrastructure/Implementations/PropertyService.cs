using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Domain.Enums;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.FileStorage;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Aqarat.Infrastructure.Implementations
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;
        private readonly PropertyMediaStorageService _mediaStorageService;


        public PropertyService(ApplicationDbContext context, PropertyMediaStorageService mediaStorageService)
        {
            _context = context;
            _mediaStorageService = mediaStorageService;
        }


        //New Fields

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetRejectedPropertiesByUserIdAsync(string userId, string language)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserIdRequired", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.UserId == userId && p.PropertyStatusId == 2 && p.IsDraft == false)
                .AsQueryable();

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    FALLicenseNumber = p.FALLicenseNumber,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }


        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetUnderReviewPropertiesByUserIdAsync(string userId, string language)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserIdRequired", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.UserId == userId && p.PropertyStatusId == 0 && p.IsDraft == false)
                .AsQueryable();

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    FALLicenseNumber = p.FALLicenseNumber,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByUserIdAsync(string userId, string language)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserIdRequired", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive && p.UserId == userId && p.PropertyStatusId == 1)
                .AsQueryable();

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    FALLicenseNumber = p.FALLicenseNumber,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        public async Task<ResponseDto<List<PropertyLiteDto>>> GetDraftPropertiesByUserIdAsync(string userId, string language)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserIdRequired", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.UserId == userId && p.IsDraft == true && p.IsActive == false)
                .AsQueryable();

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    FALLicenseNumber = p.FALLicenseNumber,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        public async Task<ResponseDto<BusinessOwnerInfoDto>> GetBusinessOwnerInfoAsync(string userId, string lang)
        {
            var user = await _context.Users
                .Where(u =>
                    !u.IsDeleted &&
                    u.Id == userId &&
                    !string.IsNullOrEmpty(u.BusinessName)
                )
                .Select(u => new BusinessOwnerInfoDto
                {
                    BusinessOwnerName = u.BusinessName,
                    BusinessOwnerLogo = AppUrlHelper.GetBusinessLogoUrl(u.BusinessLogo)
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return new ResponseDto<BusinessOwnerInfoDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", lang),
                    Data = null
                };
            }

            return new ResponseDto<BusinessOwnerInfoDto>
            {
                IsSuccess = true,
                Data = user,
                Message = LocalizationHelper.GetLocalizedMessage("BusinessOwnerFetched", lang)
            };
        }


        public async Task<ResponseDto<PropertyDetailsDto>> GetPropertyDetailsAsync(long propertyId, string language)
        {
            bool isAr = language.Equals("ar", StringComparison.OrdinalIgnoreCase);

            // جلب العقار بكل العلاقات الضرورية
            var p = await _context.Properties
                .Include(x => x.User)                          // ← ضِف هذا
                .Include(x => x.BusinessOwner)
                .Include(x => x.City)
                .Include(x => x.District)
                .Include(x => x.Category)
                .Include(x => x.PropertyType)
                .Include(x => x.PropertyStatus)
                .Include(x => x.PropertyMedia)
                .Include(x => x.PropertyAttributeValues)
                    .ThenInclude(a => a.PropertyAttribute)
                // ← وهنا لتحميل الـ PropertyFeature
                .Include(x => x.PropertyFeatureValues)
                    .ThenInclude(f => f.PropertyFeature)
                .FirstOrDefaultAsync(x => x.Id == propertyId && !x.IsDeleted);

            if (p == null)
                return new ResponseDto<PropertyDetailsDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language)
                };

            // بناء الـDTO
            var dto = new PropertyDetailsDto
            {
                Id = p.Id,
                Purpose = p.Purpose,
                PurposeText = isAr ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                RentType = p.RentType,
                RentTypeText = p.RentType.HasValue
                    ? (isAr
                        ? (p.RentType == 1 ? "شهري"
                            : p.RentType == 2 ? "سنوي"
                            : p.RentType == 3 ? "شهري+سنوي"
                            : string.Empty)
                        : (p.RentType == 1 ? "Monthly"
                            : p.RentType == 2 ? "Yearly"
                            : p.RentType == 3 ? "Monthly+Yearly"
                            : string.Empty))
                    : string.Empty,

                SaleType = p.SaleType,
                SaleTypeText = p.SaleType.HasValue
                    ? (isAr
                        ? (p.SaleType == 1 ? "ثابت"
                            : p.SaleType == 2 ? "مزاد"
                            : string.Empty)
                        : (p.SaleType == 1 ? "Fixed"
                            : p.SaleType == 2 ? "Auction"
                            : string.Empty))
                    : string.Empty,
                RentMonthlyPrice = p.RentMonthlyPrice,
                RentYearlyPrice = p.RentYearlyPrice,
                SalePrice = p.SalePrice,
                PurchasePaymentType = p.PurchasePaymentType,
                PurchasePaymentTypeText = isAr
                    ? (p.PurchasePaymentType == 1 ? "نقدي" : p.PurchasePaymentType == 2 ? "تمويل عقاري" : "نقدي + تمويل عقاري")
                    : (p.PurchasePaymentType == 1 ? "Cash" : p.PurchasePaymentType == 2 ? "Financing" : "Cash + Financing"),
                NumberOfRooms = p.PropertyAttributeValues
                    .Where(a => !a.IsDeleted && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => Convert.ToInt32(a.Value))
                    .FirstOrDefault(),

                // 🚿 عدد الحمامات
                NumberOfBathrooms = p.PropertyAttributeValues
                    .Where(a => !a.IsDeleted && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => Convert.ToInt32(a.Value))
                    .FirstOrDefault(),

                // 📐 مساحة العقار
                PropertyArea = p.PropertyAttributeValues
                    .Where(a => !a.IsDeleted && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => Convert.ToInt32(a.Value))
                    .FirstOrDefault(),
                AuctionStartPrice = p.AuctionStartPrice,
                AuctionMaxPrice = p.AuctionMaxPrice,
                AuctionStartDate = p.AuctionStartDate,
                AuctionDurationDays = p.AuctionDurationDays,
                IsNegotiable = p.IsNegotiable,
                IsFeatured = p.IsFeatured,
                FALLicenseNumber = p.FALLicenseNumber,
                AdditionalDetails = p.AdditionalDetails,

                CityId = p.CityId,
                CityName = isAr ? p.City.CityNameAr : p.City.CityNameEn,
                DistrictId = p.DistrictId,
                DistrictName = isAr ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                GoogleDistrict = p.GoogleDistrict,

                PropertyStatusId = p.PropertyStatusId ?? 0,

                IsDraft = p.IsDraft,
                IsActive = p.IsActive,
                ViewsCount = p.ViewsCount,
                CreatedAt = p.CreatedAt ?? DateTime.MinValue,
                UpdatedAt = p.UpdatedAt ?? DateTime.MinValue,

                CategoryId = p.CategoryId,
                CategoryName = isAr ? p.Category.PropertyCategoryNameAr : p.Category.PropertyCategoryNameEn,
                PropertyTypeId = p.PropertyTypeId,
                PropertyTypeName = isAr ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,

                UserId = p.UserId,
                CreatedByName = p.User != null
                                ? $"{p.User.FirstName} {p.User.LastName}"
                                : string.Empty,

                BusinessOwnerId = p.BusinessOwnerId,
                BusinessOwnerName = p.BusinessOwner?.BusinessName,
                BusinessOwnerPhone = p.BusinessOwner?.ContactPhoneNumber,
                BusinessOwnerWhatsApp = p.BusinessOwner?.WhatsAppNumber,
                BusinessOwnerLogo = p.BusinessOwner?.BusinessLogo,

                NorthBoundaryType = p.NorthBoundaryType,
                NorthBoundaryValue = p.NorthBoundaryValue,
                SouthBoundaryType = p.SouthBoundaryType,
                SouthBoundaryValue = p.SouthBoundaryValue,
                EastBoundaryType = p.EastBoundaryType,
                EastBoundaryValue = p.EastBoundaryValue,
                WestBoundaryType = p.WestBoundaryType,
                WestBoundaryValue = p.WestBoundaryValue,

                Media = p.PropertyMedia
                    .Where(m => !m.IsDeleted)
                    .OrderBy(m => m.SortOrder)
                    .Select(m => new PropertyMediaDto
                    {
                        Id = m.Id,
                        FileName = m.FileName,
                        FileType = m.FileType,
                        IsMain = m.IsMain,
                        SortOrder = m.SortOrder
                    }).ToList(),

                Attributes = p.PropertyAttributeValues
                .Where(a => !a.IsDeleted)
                .Select(a => new PropertyAttributeValueDto
                {
                    PropertyAttributeId = a.PropertyAttributeId,
                    PropertyAttributeType = a.PropertyAttribute.PropertyAttributeType,
                    PropertyAttributeName = isAr
                        ? a.PropertyAttribute.PropertyAttributeNameAr
                        : a.PropertyAttribute.PropertyAttributeNameEn,
                    PropertyAttributeUnit = isAr
                        ? a.PropertyAttribute.PropertyAttributeUnitAr
                        : a.PropertyAttribute.PropertyAttributeUnitEn,
                    Value = (a.PropertyAttribute.PropertyAttributeType == 2) // Boolean type
                    ? (a.Value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    ? (isAr ? "متوفر" : "Available")
                    : (isAr ? "غير متوفر" : "Not Available"))
                    : a.Value
                }).ToList(),

                Features = p.PropertyFeatureValues
                .Where(f => !f.IsDeleted)
                .Select(f => new PropertyFeatureValueDto
                {
                    PropertyFeatureId = f.PropertyFeatureId,
                    PropertyFeatureType = f.PropertyFeature.PropertyFeatureType,
                    PropertyFeatureName = isAr
                        ? f.PropertyFeature.PropertyFeatureNameAr
                        : f.PropertyFeature.PropertyFeatureNameEn,
                    PropertyFeatureUnit = isAr
                        ? f.PropertyFeature.PropertyFeatureUnitAr
                        : f.PropertyFeature.PropertyFeatureUnitEn,
                    Value = (f.PropertyFeature.PropertyFeatureType == 2) // Boolean type
                    ? (f.Value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    ? (isAr ? "متوفر" : "Available")
                    : (isAr ? "غير متوفر" : "Not Available"))
                    : f.Value
                }).ToList(),

            };

            return new ResponseDto<PropertyDetailsDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyDetailsFetched", language),
                Data = dto
            };
        }



        public async Task<ResponseDto<List<PropertyLiteDashboardDto>>> GetAllPendingPropertiesAsync(
            int? purpose, Guid? categoryId, Guid? propertyTypeId,
            int? minRentPrice, int? maxRentPrice,
            int? minSalePrice, int? maxSalePrice,
            int? minArea, int? maxArea,
            int? minRooms, int? maxRooms,
            int? minBathrooms, int? maxBathrooms,
            string language
        )
        {
            var lang = (language ?? "ar").ToLowerInvariant();

            var query = _context.Properties
                .Where(p => !p.IsDeleted
                         && p.ReviewStatus == ModerationStatus.Pending
                         && p.PropertyStatusId == AppConstants.UnderReviewStatusId)
                .AsQueryable();

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            // فلاتر الأسعار (حقول رقمية بالفعل) تبقى في SQL
            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) &&
                         (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice)));
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) &&
                         (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice)));
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            // ❌ لا تعمل تحويلات رقمية على AttributeValues داخل SQL
            var list = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new
                {
                    p.Id,
                    p.Purpose,
                    p.CategoryId,
                    PropertyTypeNameAr = p.PropertyType.PropertyTypeNameAr,
                    PropertyTypeNameEn = p.PropertyType.PropertyTypeNameEn,
                    CityNameAr = p.City.CityNameAr,
                    CityNameEn = p.City.CityNameEn,
                    DistrictNameAr = p.District.DistrictNameAr,
                    DistrictNameEn = p.District.DistrictNameEn,
                    p.DistrictId,
                    p.Latitude,
                    p.Longitude,

                    p.RentMonthlyPrice,
                    p.RentYearlyPrice,
                    p.SalePrice,
                    p.FALLicenseNumber,
                    p.IsNegotiable,
                    p.IsFeatured,
                    p.PurchasePaymentType,
                    p.IsActive,
                    p.IsDeleted,
                    p.DeletedAt,
                    p.CreatedAt,
                    p.UpdatedAt,
                    p.RentType,
                    p.PropertyStatusId,

                    MainImageFileName = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),

                    RoomsStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),

                    BathroomsStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),

                    AreaStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),

                    CreatedUserFirst = p.User.FirstName,
                    CreatedUserLast = p.User.LastName,
                    BusinessFirst = p.BusinessOwner.FirstName,
                    BusinessLast = p.BusinessOwner.LastName
                })
                .ToListAsync();

            // مُحوّل آمن: نص → int? (يتعامل مع "369.38" و "369,38")
            static int? SafeToInt(string? s)
            {
                if (string.IsNullOrWhiteSpace(s)) return null;
                s = s.Trim();

                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d1))
                    return (int?)Math.Round(d1, MidpointRounding.AwayFromZero);

                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out var d2))
                    return (int?)Math.Round(d2, MidpointRounding.AwayFromZero);

                var s2 = s.Replace(',', '.');
                if (decimal.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out var d3))
                    return (int?)Math.Round(d3, MidpointRounding.AwayFromZero);

                return null;
            }

            var result = new List<PropertyLiteDashboardDto>(list.Count);

            foreach (var x in list)
            {
                var rooms = SafeToInt(x.RoomsStr);
                var bathrooms = SafeToInt(x.BathroomsStr);
                var area = SafeToInt(x.AreaStr);

                // ✅ طبّق فلاتر المساحة/الغرف/الحمامات بعد التحويل (in-memory)
                if (minArea.HasValue && (!area.HasValue || area.Value < minArea.Value)) continue;
                if (maxArea.HasValue && (area.HasValue && area.Value > maxArea.Value)) continue;
                if (minRooms.HasValue && (!rooms.HasValue || rooms.Value < minRooms.Value)) continue;
                if (maxRooms.HasValue && (rooms.HasValue && rooms.Value > maxRooms.Value)) continue;
                if (minBathrooms.HasValue && (!bathrooms.HasValue || bathrooms.Value < minBathrooms.Value)) continue;
                if (maxBathrooms.HasValue && (bathrooms.HasValue && bathrooms.Value > maxBathrooms.Value)) continue;

                var dto = new PropertyLiteDashboardDto
                {
                    Id = x.Id,

                    Purpose = lang.StartsWith("ar")
                        ? (x.Purpose == 1 ? "إيجار" : "بيع")
                        : (x.Purpose == 1 ? "Rent" : "Sale"),

                    PropertyCategoryName = x.CategoryId == AppConstants.ResidentialCategoryId
                        ? (lang.StartsWith("ar") ? "سكني" : "Residential")
                        : (lang.StartsWith("ar") ? "تجاري" : "Commercial"),

                    PropertyTypeName = lang.StartsWith("ar") ? x.PropertyTypeNameAr : x.PropertyTypeNameEn,

                    City = lang.StartsWith("ar") ? x.CityNameAr : x.CityNameEn,
                    District = lang.StartsWith("ar") ? x.DistrictNameAr : x.DistrictNameEn,
                    DistrictId = x.DistrictId,

                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    IsFeatured = x.IsFeatured,
                    IsNegotiable = x.IsNegotiable,
                    FALLicenseNumber = x.FALLicenseNumber,

                    PropertyStatusId = x.PropertyStatusId == 0
                        ? (lang.StartsWith("ar") ? "تحت المراجعة" : "Under Review")
                        : x.PropertyStatusId == 1
                            ? (lang.StartsWith("ar") ? "مقبول" : "Accepted")
                            : x.PropertyStatusId == 2
                                ? (lang.StartsWith("ar") ? "مرفوض" : "Rejected")
                                : (lang.StartsWith("ar") ? "غير معروف" : "Unknown"),

                    CreatedUserName = (x.CreatedUserFirst ?? "") + " " + (x.CreatedUserLast ?? ""),
                    BusinessOwnerName = (x.BusinessFirst ?? "") + " " + (x.BusinessLast ?? ""),

                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    DeletedAt = x.DeletedAt,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,

                    PurchasePaymentType = lang.StartsWith("ar")
                        ? (x.PurchasePaymentType == 1 ? "نقدي"
                          : x.PurchasePaymentType == 2 ? "تمويل عقاري"
                          : x.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (x.PurchasePaymentType == 1 ? "Cash"
                          : x.PurchasePaymentType == 2 ? "Financing"
                          : x.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                    MonthlyOrYearly = lang.StartsWith("ar")
                        ? (x.RentType == 1 ? "شهري"
                          : x.RentType == 2 ? "سنوي"
                          : x.RentType == 3 ? "شهري + سنوي" : "")
                        : (x.RentType == 1 ? "Monthly"
                          : x.RentType == 2 ? "Yearly"
                          : x.RentType == 3 ? "Monthly + Yearly" : ""),

                    MainImage = string.IsNullOrWhiteSpace(x.MainImageFileName) ? null : x.MainImageFileName,

                    NumberOfRooms = rooms,
                    NumberOfBathrooms = bathrooms,
                    PropertyArea = area
                };

                // صياغة السعر
                dto.Price = lang.StartsWith("ar")
                    ? (x.Purpose == 1
                        ? (x.RentMonthlyPrice.HasValue && x.RentYearlyPrice.HasValue
                            ? $"سعر الإيجار: الشهري: {x.RentMonthlyPrice} ر.س | السنوي: {x.RentYearlyPrice} ر.س"
                            : x.RentMonthlyPrice.HasValue
                                ? $"الإيجار الشهري: {x.RentMonthlyPrice} ر.س"
                                : x.RentYearlyPrice.HasValue
                                    ? $"الإيجار السنوي: {x.RentYearlyPrice} ر.س"
                                    : "غير متوفر")
                        : $"السعر: {(x.SalePrice.HasValue ? $"{x.SalePrice} ر.س" : "غير متوفر")}")
                    : (x.Purpose == 1
                        ? (x.RentMonthlyPrice.HasValue && x.RentYearlyPrice.HasValue
                            ? $"Rent Price: Monthly: {x.RentMonthlyPrice} SAR | Yearly: {x.RentYearlyPrice} SAR"
                            : x.RentMonthlyPrice.HasValue
                                ? $"Monthly Rent: {x.RentMonthlyPrice} SAR"
                                : x.RentYearlyPrice.HasValue
                                    ? $"Yearly Rent: {x.RentYearlyPrice} SAR"
                                    : "Not Available")
                        : $"Price: {(x.SalePrice.HasValue ? $"{x.SalePrice} SAR" : "Not Available")}");

                result.Add(dto);
            }

            if (result.Count == 0)
            {
                return new ResponseDto<List<PropertyLiteDashboardDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteDashboardDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteDashboardDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = result
            };
        }


        public async Task<ResponseDto<List<PropertyLiteDashboardDto>>> GetAllPropertiesAsync(
            string? UserId, int? purpose, Guid? categoryId, Guid? propertyTypeId,
            int? minRentPrice, int? maxRentPrice,
            int? minSalePrice, int? maxSalePrice,
            int? minArea, int? maxArea,
            int? minRooms, int? maxRooms,
            int? minBathrooms, int? maxBathrooms,
            string language
        )
        {
            var query = _context.Properties.IgnoreQueryFilters().AsQueryable();

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1) // ✅ الفلترة بناءً على الإيجار
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice)
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice)
                    );
                }
            }
            else if (purpose == 2) //  الفلترة بناءً على البيع
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            //  تصفية العقارات بناءً على المساحة من PropertyAttributeValues
            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxArea.Value);
            }

            //  تصفية العقارات بناءً على عدد الغرف من PropertyAttributeValues
            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxRooms.Value);
            }

            //  تصفية العقارات بناءً على عدد الحمامات من PropertyAttributeValues
            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxBathrooms.Value);
            }


            var properties = await query.Select(p => new PropertyLiteDashboardDto
            {
                Id = p.Id,

                // الغرض
                Purpose = language.ToLower() == "ar" ?
                (p.Purpose == 1 ? "إيجار" : "بيع") :
                (p.Purpose == 1 ? "Rent" : "Sale"),

                // التصنيف
                PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),

                // نوع العقار
                PropertyTypeName = language.ToLower() == "ar"
                ? p.PropertyType.PropertyTypeNameAr
                : p.PropertyType.PropertyTypeNameEn,

                // المدينة والحي
                City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                DistrictId = p.DistrictId,

                Latitude = p.Latitude,
                Longitude = p.Longitude,

                IsFeatured = p.IsFeatured,
                IsNegotiable = p.IsNegotiable,

                FALLicenseNumber = p.FALLicenseNumber,
                PropertyStatusId =
                p.PropertyStatusId == 0
                    ? (language.ToLower() == "ar" ? "تحت المراجعة" : "Under Review")
                : p.PropertyStatusId == 1
                    ? (language.ToLower() == "ar" ? "مقبول" : "Accepted")
                : p.PropertyStatusId == 2
                    ? (language.ToLower() == "ar" ? "مرفوض" : "Rejected")
                : (language.ToLower() == "ar" ? "غير معروف" : "Unknown"),
                CreatedUserName = p.User.FirstName + " " + p.User.LastName,
                BusinessOwnerName = p.BusinessOwner.FirstName + " " + p.BusinessOwner.LastName,

                IsActive = p.IsActive,
                IsDeleted = p.IsDeleted,
                DeletedAt = p.DeletedAt,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,

                // نوع الدفع
                PurchasePaymentType = language.ToLower() == "ar" ?
                (p.PurchasePaymentType == 1 ? "نقدي" :
                    p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                    p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "") :
                (p.PurchasePaymentType == 1 ? "Cash" :
                    p.PurchasePaymentType == 2 ? "Financing" :
                    p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                // نوع الإيجار الشهري/سنوي/كلاهما
                MonthlyOrYearly = language.ToLower() == "ar" ?
                (p.RentType == 1 ? "شهري" :
                    p.RentType == 2 ? "سنوي" :
                    p.RentType == 3 ? "شهري + سنوي" : "") :
                (p.RentType == 1 ? "Monthly" :
                    p.RentType == 2 ? "Yearly" :
                    p.RentType == 3 ? "Monthly + Yearly" : ""),

                MainImage = _context.PropertyMedia
                .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                .Select(m => m.FileName)
                .FirstOrDefault(),

                NumberOfRooms = _context.PropertyAttributeValues
                .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                .Select(a => int.Parse(a.Value))
                .FirstOrDefault(),

                NumberOfBathrooms = _context.PropertyAttributeValues
                .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                .Select(a => int.Parse(a.Value))
                .FirstOrDefault(),

                PropertyArea = _context.PropertyAttributeValues
                .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                .Select(a => int.Parse(a.Value))
                .FirstOrDefault(),

                // السعر بصياغة محسنة
                Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")

            }).ToListAsync();


            if (properties == null || properties.Count == 0)
            {
                return new ResponseDto<List<PropertyLiteDashboardDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteDashboardDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteDashboardDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }


        public async Task<ResponseDto<object>> UploadImageByPropertyIdAsync(CreatePropertyStepFourDto dto, IFormFile? mediaFile, string language)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            if (mediaFile == null || mediaFile.Length == 0)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoMediaFileProvided", language)
                };
            }

            // 🔹 استخدم `_mediaStorageService` بدلًا من `new PropertyMediaStorageService()`
            var fileResponse = await _mediaStorageService.SavePropertyMediaAsync(mediaFile, property.Id);

            // 🔹 التحقق مما إذا كانت العملية ناجحة
            if (!fileResponse.IsSuccess || string.IsNullOrEmpty(fileResponse.Data))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("FileUploadFailed", language)
                };
            }

            // 🔹 استخراج اسم الملف
            string filePath = fileResponse.Data;
            string fileName = Path.GetFileName(filePath);

            var media = new PropertyMedia
            {
                PropertyId = property.Id,
                FileType = dto.FileType,
                FileName = filePath,
                UploadedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsMain = dto.IsMain,
                SortOrder = dto.SortOrder,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.PropertyMedia.Add(media);
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepFourCompleted", language),
                Data = new
                {
                    FileName = fileName
                }
            };
        }

        public async Task<ResponseDto<object>> SetMainPropertyMediaByFileNameAsync(string fileName, string language)
        {
            // 1. ابحث عن ملف الميديا المطلوب
            var targetMedia = await _context.PropertyMedia
                .FirstOrDefaultAsync(m => m.FileName == fileName && !m.IsDeleted);

            if (targetMedia == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyMediaNotFound", language)
                };
            }

            // 2. جلب كل ملفات الميديا الخاصة بهذا العقار (PropertyId)
            var relatedMedia = await _context.PropertyMedia
                .Where(m => m.PropertyId == targetMedia.PropertyId && !m.IsDeleted)
                .ToListAsync();

            // 3. ضَع العلامة IsMain=true للملف المطلوب وباقي الملفات false
            foreach (var m in relatedMedia)
            {
                m.IsMain = m.FileName == fileName;
                m.UpdatedAt = DateTime.UtcNow;
            }

            // 4. احفظ التغييرات
            _context.PropertyMedia.UpdateRange(relatedMedia);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                // يمكنك إضافة مفتاح جديد في LocalizationHelper مثل "PropertyMediaMainSet"
                Message = LocalizationHelper.GetLocalizedMessage("PropertyMediaUpdated", language)
            };
        }


        // ===== PropertyAttributes =====

        public async Task<ResponseDto<object>> CreatePropertyAttributeAsync(CreatePropertyAttributeDto dto, string language)
        {
            var entity = new PropertyAttribute
            {
                Id = Guid.NewGuid(),
                PropertyAttributeNameEn = dto.NameEn,
                PropertyAttributeNameAr = dto.NameAr,
                PropertyAttributeType = dto.PropertyAttributeType,
                PropertyAttributeUnitEn = dto.UnitEn,
                PropertyAttributeUnitAr = dto.UnitAr,
                PropertyAttributeOptionsEn = dto.OptionsEn,
                PropertyAttributeOptionsAr = dto.OptionsAr,
                PropertyAttributeDescriptionsEn = dto.DescriptionsEn,
                PropertyAttributeDescriptionsAr = dto.DescriptionsAr,
                SortOrder = dto.SortOrder,

                // حقول الـ Audit
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.PropertyAttributes.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributeCreated", language)
            };
        }

        public async Task<ResponseDto<object>> UpdatePropertyAttributeAsync(Guid attributeId, UpdatePropertyAttributeDto dto, string language)
        {
            var entity = await _context.PropertyAttributes
                .FirstOrDefaultAsync(a => a.Id == attributeId && !a.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributeNotFound", language)
                };
            }

            // تعديل الحقول
            entity.PropertyAttributeNameEn = dto.NameEn;
            entity.PropertyAttributeNameAr = dto.NameAr;
            entity.PropertyAttributeType = dto.PropertyAttributeType;
            entity.PropertyAttributeUnitEn = dto.UnitEn;
            entity.PropertyAttributeUnitAr = dto.UnitAr;
            entity.PropertyAttributeOptionsEn = dto.OptionsEn;
            entity.PropertyAttributeOptionsAr = dto.OptionsAr;
            entity.PropertyAttributeDescriptionsEn = dto.DescriptionsEn;
            entity.PropertyAttributeDescriptionsAr = dto.DescriptionsAr;
            entity.SortOrder = dto.SortOrder;

            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyAttributes.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributeUpdated", language)
            };
        }

        public async Task<ResponseDto<object>> DeletePropertyAttributeAsync(Guid attributeId, string language)
        {
            var entity = await _context.PropertyAttributes
                .FirstOrDefaultAsync(a => a.Id == attributeId && !a.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributeNotFound", language)
                };
            }

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyAttributes.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributeDeleted", language)
            };
        }

        // ===== PropertyFeatures =====

        public async Task<ResponseDto<List<PropertyFeatureDto>>> GetAllPropertyFeaturesAsync(string language)
        {
            bool isAr = language.ToLower() == "ar";
            var features = await _context.PropertyFeatures
                .Where(f => !f.IsDeleted)
                .OrderBy(f => f.SortOrder)
                .Select(f => new PropertyFeatureDto
                {
                    PropertyFeatureId = f.Id,
                    PropertyFeatureName = isAr ? f.PropertyFeatureNameAr : f.PropertyFeatureNameEn,
                    PropertyFeatureType = f.PropertyFeatureType,
                    PropertyFeatureUnit = isAr ? f.PropertyFeatureUnitAr : f.PropertyFeatureUnitEn,
                    PropertyFeatureOptions = isAr ? f.PropertyFeatureOptionsAr : f.PropertyFeatureOptionsEn,
                    PropertyFeatureDescriptions = isAr ? f.PropertyFeatureDescriptionsAr : f.PropertyFeatureDescriptionsEn,
                    SortOrder = f.SortOrder
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyFeatureDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeaturesFetched", language),
                Data = features
            };
        }

        public async Task<ResponseDto<PropertyFeatureDto>> GetPropertyFeatureByIdAsync(Guid featureId, string language)
        {
            bool isAr = language.ToLower() == "ar";
            var entity = await _context.PropertyFeatures
                .FirstOrDefaultAsync(f => f.Id == featureId && !f.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<PropertyFeatureDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureNotFound", language),
                    Data = null
                };
            }

            var dto = new PropertyFeatureDto
            {
                PropertyFeatureId = entity.Id,
                PropertyFeatureName = isAr ? entity.PropertyFeatureNameAr : entity.PropertyFeatureNameEn,
                PropertyFeatureType = entity.PropertyFeatureType,
                PropertyFeatureUnit = isAr ? entity.PropertyFeatureUnitAr : entity.PropertyFeatureUnitEn,
                PropertyFeatureOptions = isAr ? entity.PropertyFeatureOptionsAr : entity.PropertyFeatureOptionsEn,
                PropertyFeatureDescriptions = isAr ? entity.PropertyFeatureDescriptionsAr : entity.PropertyFeatureDescriptionsEn,
                SortOrder = entity.SortOrder
            };

            return new ResponseDto<PropertyFeatureDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureFetched", language),
                Data = dto
            };
        }

        public async Task<ResponseDto<object>> CreatePropertyFeatureAsync(CreatePropertyFeatureDto dto, string language)
        {
            var entity = new PropertyFeature
            {
                Id = Guid.NewGuid(),
                PropertyFeatureNameEn = dto.NameEn,
                PropertyFeatureNameAr = dto.NameAr,
                PropertyFeatureType = dto.PropertyFeatureType,
                PropertyFeatureUnitEn = dto.UnitEn,
                PropertyFeatureUnitAr = dto.UnitAr,
                PropertyFeatureOptionsEn = dto.OptionsEn,
                PropertyFeatureOptionsAr = dto.OptionsAr,
                PropertyFeatureDescriptionsEn = dto.DescriptionsEn,
                PropertyFeatureDescriptionsAr = dto.DescriptionsAr,
                SortOrder = dto.SortOrder,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.PropertyFeatures.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureCreated", language)
            };
        }

        public async Task<ResponseDto<object>> UpdatePropertyFeatureAsync(Guid featureId, UpdatePropertyFeatureDto dto, string language)
        {
            var entity = await _context.PropertyFeatures
                .FirstOrDefaultAsync(f => f.Id == featureId && !f.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureNotFound", language)
                };
            }

            entity.PropertyFeatureNameEn = dto.NameEn;
            entity.PropertyFeatureNameAr = dto.NameAr;
            entity.PropertyFeatureType = dto.PropertyFeatureType;
            entity.PropertyFeatureUnitEn = dto.UnitEn;
            entity.PropertyFeatureUnitAr = dto.UnitAr;
            entity.PropertyFeatureOptionsEn = dto.OptionsEn;
            entity.PropertyFeatureOptionsAr = dto.OptionsAr;
            entity.PropertyFeatureDescriptionsEn = dto.DescriptionsEn;
            entity.PropertyFeatureDescriptionsAr = dto.DescriptionsAr;
            entity.SortOrder = dto.SortOrder;

            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyFeatures.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureUpdated", language)
            };
        }

        public async Task<ResponseDto<object>> DeletePropertyFeatureAsync(Guid featureId, string language)
        {
            var entity = await _context.PropertyFeatures
                .FirstOrDefaultAsync(f => f.Id == featureId && !f.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureNotFound", language)
                };
            }

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyFeatures.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeatureDeleted", language)
            };
        }

        // ─── Create a new PropertyType ───────────────────────────────────────
        public async Task<ResponseDto<object>> CreatePropertyTypeAsync(
            CreatePropertyTypeDto dto,
            string language)
        {
            var entity = new PropertyType
            {
                Id = Guid.NewGuid(),
                CategoryId = dto.CategoryId,
                PropertyTypeNameEn = dto.NameEn,
                PropertyTypeNameAr = dto.NameAr,
                SortOrder = dto.SortOrder,

                // ─── Audit / Soft‐Delete fields ────────────────────────────
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.PropertyTypes.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyTypeCreated", language)
            };
        }

        // ─── Update an existing PropertyType ─────────────────────────────────
        public async Task<ResponseDto<object>> UpdatePropertyTypeAsync(
            Guid id,
            UpdatePropertyTypeDto dto,
            string language)
        {
            var entity = await _context.PropertyTypes
                .FirstOrDefaultAsync(pt => pt.Id == id && !pt.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyTypeNotFound", language)
                };
            }

            // Apply changes
            entity.PropertyTypeNameEn = dto.NameEn;
            entity.PropertyTypeNameAr = dto.NameAr;
            entity.SortOrder = dto.SortOrder;

            // bump UpdatedAt
            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyTypes.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyTypeUpdated", language)
            };
        }

        // ─── Soft‐Delete a PropertyType ───────────────────────────────────────
        public async Task<ResponseDto<object>> DeletePropertyTypeAsync(
            Guid id,
            string language)
        {
            var entity = await _context.PropertyTypes
                .FirstOrDefaultAsync(pt => pt.Id == id && !pt.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyTypeNotFound", language)
                };
            }

            // Soft‐delete logic
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.PropertyTypes.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyTypeDeleted", language)
            };
        }


        // ─── Create a new City ─────────────────────────────────────────────────
        public async Task<ResponseDto<object>> CreateCityAsync(
            CreateCityDto dto,
            string language)
        {
            var entity = new City
            {
                CityNameEn = dto.NameEn,
                CityNameAr = dto.NameAr,
                SortOrder = dto.SortOrder,

                // ─── Audit / Soft‐Delete fields ─────────────────────────────
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.Cities.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("CityCreated", language)
            };
        }

        // ─── Update an existing City ────────────────────────────────────────────
        public async Task<ResponseDto<object>> UpdateCityAsync(
            int id,
            UpdateCityDto dto,
            string language)
        {
            var entity = await _context.Cities
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("CityNotFound", language)
                };
            }

            // Apply changes
            entity.CityNameEn = dto.NameEn;
            entity.CityNameAr = dto.NameAr;
            entity.SortOrder = dto.SortOrder;

            // bump UpdatedAt
            entity.UpdatedAt = DateTime.UtcNow;

            _context.Cities.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("CityUpdated", language)
            };
        }

        // ─── Soft‐Delete a City ─────────────────────────────────────────────────
        public async Task<ResponseDto<object>> DeleteCityAsync(
            int id,
            string language)
        {
            var entity = await _context.Cities
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("CityNotFound", language)
                };
            }

            // Soft‐delete logic
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.Cities.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("CityDeleted", language)
            };
        }


        // ─── Create a new District ──────────────────────────────────────────────
        public async Task<ResponseDto<object>> CreateDistrictAsync(
            CreateDistrictDto dto,
            string language)
        {
            var entity = new District
            {
                DistrictNameEn = dto.NameEn,
                DistrictNameAr = dto.NameAr,
                SortOrder = dto.SortOrder,

                // ─── Audit / Soft‐Delete fields ─────────────────────────────
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.Districts.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("DistrictCreated", language)
            };
        }

        // ─── Update an existing District ─────────────────────────────────────────
        public async Task<ResponseDto<object>> UpdateDistrictAsync(
            int id,
            UpdateDistrictDto dto,
            string language)
        {
            var entity = await _context.Districts
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DistrictNotFound", language)
                };
            }

            // Apply changes
            entity.DistrictNameEn = dto.NameEn;
            entity.DistrictNameAr = dto.NameAr;
            entity.SortOrder = dto.SortOrder;
            entity.CityId = dto.CityId;

            // bump UpdatedAt
            entity.UpdatedAt = DateTime.UtcNow;

            _context.Districts.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("DistrictUpdated", language)
            };
        }

        // ─── Soft‐Delete a District ───────────────────────────────────────────────
        public async Task<ResponseDto<object>> DeleteDistrictAsync(
            int id,
            string language)
        {
            var entity = await _context.Districts
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            if (entity == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DistrictNotFound", language)
                };
            }

            // Soft‐delete logic
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.Districts.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("DistrictDeleted", language)
            };
        }


        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByAqaratUniqueIdAsync(string aqaratUniqueId, string language)
        {
            if (string.IsNullOrWhiteSpace(aqaratUniqueId))
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AqaratUniqueIdRequired", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            // find the ApplicationUser by AqaratUniqueId
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.AqaratUniqueId == aqaratUniqueId);

            if (user == null)
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            // query all non-deleted properties where this user is owner or business owner
            var query = _context.Properties
                .Where(p => !p.IsDeleted
                            && (p.UserId == user.Id || p.BusinessOwnerId == user.Id))
                .OrderByDescending(p => p.CreatedAt);

            var properties = await query
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar"
                        ? (p.Purpose == 1 ? "إيجار" : "بيع")
                        : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar"
                        ? p.PropertyType.PropertyTypeNameAr
                        : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar"
                        ? p.City.CityNameAr
                        : p.City.CityNameEn,
                    District = language.ToLower() == "ar"
                        ? p.District.DistrictNameAr
                        : p.District.DistrictNameEn,
                    DistrictId = p.District.Id,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    FALLicenseNumber = p.FALLicenseNumber,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي"
                          : p.PurchasePaymentType == 2 ? "تمويل عقاري"
                          : p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash"
                          : p.PurchasePaymentType == 2 ? "Financing"
                          : p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                        .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")


                })
                .ToListAsync();

            if (properties.Count == 0)
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }


        public async Task<ResponseDto<string>> GetPropertyAdditionalDetailsAsync(long propertyId, string language)
        {
            // ابحث عن العقار المراد مع شرط ألا يكون محذوفًا
            // سنجلب فقط حقل AdditionalDetails لتقليل التحميل
            var additionalDetails = await _context.Properties
                .Where(p => p.Id == propertyId && !p.IsDeleted)
                .Select(p => p.AdditionalDetails)
                .FirstOrDefaultAsync();

            // لو لم يتم العثور على العقار أو كان محذوفًا
            if (additionalDetails == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language),
                    Data = null
                };
            }

            // إعادة الـAdditionalDetails
            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAdditionalDetailsFetched", language),
                Data = additionalDetails
            };
        }


        public async Task<ResponseDto<List<string>>> GetPropertyBoundariesAsync(long propertyId, string language)
        {
            var isArabic = language.ToLower() == "ar";

            // جلب العقار مع حقول الـBoundaries فقط
            var prop = await _context.Properties
                .Where(p => p.Id == propertyId && !p.IsDeleted)
                .Select(p => new
                {
                    p.NorthBoundaryType,
                    p.NorthBoundaryValue,
                    p.SouthBoundaryType,
                    p.SouthBoundaryValue,
                    p.EastBoundaryType,
                    p.EastBoundaryValue,
                    p.WestBoundaryType,
                    p.WestBoundaryValue
                })
                .FirstOrDefaultAsync();

            if (prop == null)
            {
                return new ResponseDto<List<string>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language),
                    Data = new List<string>()
                };
            }

            // إعداد قائمة سترجِع أربع جُمل (جملة لكل اتجاه)
            var boundaryTexts = new List<string>();

            // ابني النص الكامل لكل اتجاه على حدة
            boundaryTexts.Add(BuildBoundaryText(
                direction: isArabic ? "شمالًا" : "North",
                boundaryType: prop.NorthBoundaryType,
                boundaryValue: prop.NorthBoundaryValue,
                isArabic: isArabic
            ));

            boundaryTexts.Add(BuildBoundaryText(
                direction: isArabic ? "جنوبًا" : "South",
                boundaryType: prop.SouthBoundaryType,
                boundaryValue: prop.SouthBoundaryValue,
                isArabic: isArabic
            ));

            boundaryTexts.Add(BuildBoundaryText(
                direction: isArabic ? "شرقًا" : "East",
                boundaryType: prop.EastBoundaryType,
                boundaryValue: prop.EastBoundaryValue,
                isArabic: isArabic
            ));

            boundaryTexts.Add(BuildBoundaryText(
                direction: isArabic ? "غربًا" : "West",
                boundaryType: prop.WestBoundaryType,
                boundaryValue: prop.WestBoundaryValue,
                isArabic: isArabic
            ));

            return new ResponseDto<List<string>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyBoundariesFetched", language),
                Data = boundaryTexts
            };
        }

        /// <summary>
        ///  تبني نصًّا مفيدًا لعرض الحدّ، مثل (شمالًا: شارع - عرضه 20م) بالعربي
        ///  أو ("North: Street - width 20m") بالإنجليزي.
        /// </summary>
        private string BuildBoundaryText(string direction, byte? boundaryType, string boundaryValue, bool isArabic)
        {
            // لو لم يتم تعيين أي قيمة، قد يكون فارغًا
            if (boundaryType == null && string.IsNullOrWhiteSpace(boundaryValue))
            {
                return $"{direction}: -"; // لا يوجد معلومات
            }

            // تحديد اسم الـBoundaryType بناءً على اللغة
            var typeText = GetBoundaryTypeName(boundaryType, isArabic);

            // جمع الكل في نصّ واحد
            // بإمكانك تعديل التنسيق كما تحبّ
            // مثلاً: "شمالًا: شارع - عرضه 20م" أو "North: Street - width 20m"
            return $"{direction}: {typeText}{(string.IsNullOrWhiteSpace(boundaryValue) ? "" : " ( " + boundaryValue + " ) ")}";
        }

        /// <summary>
        ///  تُعيد اسم نوع الحدّ (شارع / قطعة أرض) أو (Street / Plot) بناءً على اللغة والقيمة.
        /// </summary>
        private string GetBoundaryTypeName(byte? boundaryType, bool isArabic)
        {
            if (!boundaryType.HasValue)
                return isArabic ? "بدون نوع" : "No Type";

            // مثلاً لو 1 = شارع، 2 = قطعة أرض
            switch (boundaryType.Value)
            {
                case 1:
                    return isArabic ? "شارع, عرضه" : "Street, Width";
                case 2:
                    return isArabic ? "قطعة أرض, رقمها" : "Plot, Num.";
                // لو لديك أنواع أكثر أضفها هنا
                default:
                    return isArabic ? "غير معروف" : "Unknown";
            }
        }

        public async Task<ResponseDto<object>> DeletePropertyMediaByFileNameAsync(string fileName, string language)
        {
            // 1. ابحث عن ملف الميديا في قاعدة البيانات (بشرط ألا يكون محذوفًا سابقًا)
            var media = await _context.PropertyMedia
                .FirstOrDefaultAsync(m => m.FileName == fileName && !m.IsDeleted);

            if (media == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyMediaNotFound", language)
                };
            }

            // 2. قم بعمل Soft Delete
            media.IsDeleted = true;
            media.DeletedAt = DateTime.UtcNow;
            media.UpdatedAt = DateTime.UtcNow;
            _context.PropertyMedia.Update(media);
            await _context.SaveChangesAsync();

            // 3. حذف الملف فعليًا من السيرفر عبر `PropertyMediaStorageService`
            var fileDeleteResult = await _mediaStorageService.DeletePropertyMediaFileAsync(fileName);
            if (!fileDeleteResult.IsSuccess)
            {
                // تنبيه: لو رغبت في إعادة تعيين الـ IsDeleted=false عند الفشل تستطيع فعل ذلك
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("FileDeleteFailed", language)
                };
            }

            // 4. لو تم كل شيء بنجاح
            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyMediaDeleted", language)
            };
        }



        public async Task<ResponseDto<object>> DeletePropertyAsync(long propertyId, string language)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId && !p.IsDeleted);

            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language)
                };
            }

            // Soft‐delete logic:
            property.IsDeleted = true;
            property.DeletedAt = DateTime.UtcNow;

            // Also update UpdatedAt (so you know when it was soft‐deleted):
            property.UpdatedAt = DateTime.UtcNow;


            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyDeleted", language)
            };
        }


        public async Task<ResponseDto<FullPropertyDetailsDto>> EditPropertyFullAsync(FullPropertyDetailsDto dto, string language)
        {
            var property = await _context.Properties
                .Include(p => p.PropertyAttributeValues)
                .Include(p => p.PropertyFeatureValues)
                .FirstOrDefaultAsync(p => p.Id == dto.Id && !p.IsDeleted);

            if (property == null)
            {
                return new ResponseDto<FullPropertyDetailsDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language)
                };
            }

            // ✅ تحديث الخصائص الأساسية
            property.Purpose = dto.Purpose;
            property.RentType = dto.RentType;
            property.SaleType = dto.SaleType;
            property.RentMonthlyPrice = dto.RentMonthlyPrice;
            property.RentYearlyPrice = dto.RentYearlyPrice;
            property.SalePrice = dto.SalePrice;
            property.PurchasePaymentType = dto.PurchasePaymentType;
            property.AuctionStartPrice = dto.AuctionStartPrice;
            property.AuctionMaxPrice = dto.AuctionMaxPrice;
            property.AuctionStartDate = dto.AuctionStartDate;
            property.AuctionDurationDays = dto.AuctionDurationDays;
            property.IsNegotiable = dto.IsNegotiable;
            property.CityId = dto.CityId;
            property.DistrictId = dto.DistrictId;
            property.CategoryId = dto.CategoryId;
            property.PropertyTypeId = dto.PropertyTypeId;
            property.NorthBoundaryType = dto.NorthBoundaryType;
            property.NorthBoundaryValue = dto.NorthBoundaryValue;
            property.SouthBoundaryType = dto.SouthBoundaryType;
            property.SouthBoundaryValue = dto.SouthBoundaryValue;
            property.EastBoundaryType = dto.EastBoundaryType;
            property.EastBoundaryValue = dto.EastBoundaryValue;
            property.WestBoundaryType = dto.WestBoundaryType;
            property.WestBoundaryValue = dto.WestBoundaryValue;
            property.IsFeatured = dto.IsFeatured;
            property.FALLicenseNumber = dto.FALLicenseNumber;
            property.AdditionalDetails = dto.AdditionalDetails;
            property.Latitude = dto.Latitude;
            property.Longitude = dto.Longitude;
            property.GoogleDistrict = dto.GoogleDistrict;
            property.Location = new NetTopologySuite.Geometries.Point((double)(dto.Longitude ?? 0), (double)(dto.Latitude ?? 0)) { SRID = 4326 };
            property.IsDraft = false;
            property.PropertyStatusId = 0;

            // ✅ تحديث السمات
            try
            {
                await UpdateDynamicAttributesAsync(property.Id, dto.Attributes);
            }
            catch (Exception ex)
            {
                return new ResponseDto<FullPropertyDetailsDto>
                {
                    IsSuccess = false,
                    Message = $"خطأ أثناء تحديث السمات: {ex.Message}"
                };
            }


            // ✅ تحديث الميزات
            if (dto.Features != null && dto.Features.Count > 0)
            {
                await UpdatePropertyFeaturesAsync(property.Id, dto.Features);
            }

            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // ✅ إعادة تحميل القيم المحدثة
            var updatedAttributes = await _context.PropertyAttributeValues
                .Where(a => a.PropertyId == property.Id && !a.IsDeleted)
                .Select(a => new PropertyAttributeValueDto
                {
                    PropertyAttributeId = a.PropertyAttributeId,
                    Value = a.Value
                }).ToListAsync();

            var updatedFeatures = await _context.PropertyFeatureValues
                .Where(f => f.PropertyId == property.Id && !f.IsDeleted)
                .Select(f => new PropertyFeatureValueDto
                {
                    PropertyFeatureId = f.PropertyFeatureId,
                    Value = f.Value
                }).ToListAsync();


            // ✅ بناء نسخة محدثة من DTO
            var updatedDto = new FullPropertyDetailsDto
            {
                Id = property.Id,
                UserId = property.UserId,
                Purpose = property.Purpose,
                RentType = property.RentType,
                SaleType = property.SaleType,
                RentMonthlyPrice = property.RentMonthlyPrice,
                RentYearlyPrice = property.RentYearlyPrice,
                SalePrice = property.SalePrice,
                PurchasePaymentType = property.PurchasePaymentType,
                AuctionStartPrice = property.AuctionStartPrice,
                AuctionMaxPrice = property.AuctionMaxPrice,
                AuctionStartDate = property.AuctionStartDate,
                AuctionDurationDays = property.AuctionDurationDays,
                IsNegotiable = property.IsNegotiable,
                CityId = property.CityId,
                DistrictId = property.DistrictId,
                CategoryId = property.CategoryId,
                PropertyTypeId = property.PropertyTypeId,
                NorthBoundaryType = property.NorthBoundaryType,
                NorthBoundaryValue = property.NorthBoundaryValue,
                SouthBoundaryType = property.SouthBoundaryType,
                SouthBoundaryValue = property.SouthBoundaryValue,
                EastBoundaryType = property.EastBoundaryType,
                EastBoundaryValue = property.EastBoundaryValue,
                WestBoundaryType = property.WestBoundaryType,
                WestBoundaryValue = property.WestBoundaryValue,
                IsFeatured = property.IsFeatured,
                FALLicenseNumber = property.FALLicenseNumber,
                AdditionalDetails = property.AdditionalDetails,
                Latitude = property.Latitude,
                Longitude = property.Longitude,
                GoogleDistrict = property.GoogleDistrict,
                Attributes = updatedAttributes,
                Features = updatedFeatures,
            };

            return new ResponseDto<FullPropertyDetailsDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyUpdated", language),
                Data = updatedDto
            };
        }


        public async Task<ResponseDto<FullPropertyDetailsDto>> GetFullPropertyDetailsForEditAsync(long propertyId, string language)
        {
            bool isArabic = language.ToLower() == "ar";

            var property = await _context.Properties
                .Include(p => p.PropertyAttributeValues)
                .Include(p => p.PropertyFeatureValues)
                .Include(p => p.PropertyMedia)
                //.Include(p => p.Category)
                //.Include(p => p.PropertyType)
                //.Include(p => p.City)
                //.Include(p => p.District)
                .FirstOrDefaultAsync(p => p.Id == propertyId && !p.IsDeleted);

            if (property == null)
            {
                return new ResponseDto<FullPropertyDetailsDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language)
                };
            }

            // تحميل أسماء الخصائص والمميزات دفعة واحدة
            var attributeNames = await _context.PropertyAttributes
                .Where(attr => property.PropertyAttributeValues.Select(a => a.PropertyAttributeId).Contains(attr.Id))
                .ToDictionaryAsync(attr => attr.Id, attr => isArabic ? attr.PropertyAttributeNameAr : attr.PropertyAttributeNameEn);

            var featureNames = await _context.PropertyFeatures
                .Where(f => property.PropertyFeatureValues.Select(feat => feat.PropertyFeatureId).Contains(f.Id))
                .ToDictionaryAsync(f => f.Id, f => isArabic ? f.PropertyFeatureNameAr : f.PropertyFeatureNameEn);

            var dto = new FullPropertyDetailsDto
            {
                Id = property.Id,
                UserId = property.UserId,
                Purpose = property.Purpose,
                RentType = property.RentType,
                SaleType = property.SaleType,
                RentMonthlyPrice = property.RentMonthlyPrice,
                RentYearlyPrice = property.RentYearlyPrice,
                SalePrice = property.SalePrice,
                PurchasePaymentType = property.PurchasePaymentType,
                AuctionStartPrice = property.AuctionStartPrice,
                AuctionMaxPrice = property.AuctionMaxPrice,
                AuctionStartDate = property.AuctionStartDate,
                AuctionDurationDays = property.AuctionDurationDays,
                IsNegotiable = property.IsNegotiable,
                CityId = property.CityId,
                DistrictId = property.DistrictId,
                //CityName = isArabic ? property.City.CityNameAr : property.City.CityNameEn,
                //DistrictName = isArabic ? property.District.DistrictNameAr : property.District.DistrictNameEn,
                CategoryId = property.CategoryId,
                //PropertyCategoryName = language.ToLower() == "ar" ? property.Category.PropertyCategoryNameAr : property.Category.PropertyCategoryNameEn,
                PropertyTypeId = property.PropertyTypeId,
                //PropertyTypeName = language.ToLower() == "ar" ? property.PropertyType.PropertyTypeNameAr : property.PropertyType.PropertyTypeNameEn,
                NorthBoundaryType = property.NorthBoundaryType,
                NorthBoundaryValue = property.NorthBoundaryValue,
                SouthBoundaryType = property.SouthBoundaryType,
                SouthBoundaryValue = property.SouthBoundaryValue,
                EastBoundaryType = property.EastBoundaryType,
                EastBoundaryValue = property.EastBoundaryValue,
                WestBoundaryType = property.WestBoundaryType,
                WestBoundaryValue = property.WestBoundaryValue,
                IsFeatured = property.IsFeatured,
                FALLicenseNumber = property.FALLicenseNumber,
                AdditionalDetails = property.AdditionalDetails,
                Latitude = property.Latitude,
                Longitude = property.Longitude,
                GoogleDistrict = property.GoogleDistrict,

                Attributes = property.PropertyAttributeValues
                    .Where(a => !a.IsDeleted)
                    .Select(a => new PropertyAttributeValueDto
                    {
                        PropertyAttributeId = a.PropertyAttributeId,
                        Value = a.Value,
                        //AttributeName = attributeNames.ContainsKey(a.PropertyAttributeId) ? attributeNames[a.PropertyAttributeId] : "Unknown"
                    }).ToList(),

                Features = property.PropertyFeatureValues
                    .Where(f => !f.IsDeleted)
                    .Select(f => new PropertyFeatureValueDto
                    {
                        PropertyFeatureId = f.PropertyFeatureId,
                        Value = f.Value,
                        //FeatureName = featureNames.ContainsKey(f.PropertyFeatureId) ? featureNames[f.PropertyFeatureId] : "Unknown"
                    }).ToList(),

                Media = property.PropertyMedia
                    .Where(m => !m.IsDeleted)
                    .Select(m => new PropertyMediaDto
                    {
                        Id = m.Id,
                        FileName = m.FileName,
                        FileType = m.FileType,
                        IsMain = m.IsMain,
                        SortOrder = m.SortOrder
                    }).ToList()
            };

            return new ResponseDto<FullPropertyDetailsDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyDetailsFetched", language),
                Data = dto
            };
        }


        public async Task<ResponseDto<BusinessOwnerDto>> GetBusinessOwnerByPropertyIdAsync(long propertyId, string language)
        {
            var property = await _context.Properties
                .Include(p => p.BusinessOwner)
                .FirstOrDefaultAsync(p => p.Id == propertyId && !p.IsDeleted && p.IsActive);

            if (property == null || property.BusinessOwner == null)
            {
                return new ResponseDto<BusinessOwnerDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyOrOwnerNotFound", language)
                };
            }

            var owner = property.BusinessOwner;

            var dto = new BusinessOwnerDto
            {
                Id = owner.Id,
                BusinessName = owner.BusinessName,
                BusinessLogo = owner.BusinessLogo,

            };

            return new ResponseDto<BusinessOwnerDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("BusinessOwnerFetched", language),
                Data = dto
            };
        }

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesByUserAndBusinessAsync(
        int? purpose, Guid? categoryId, Guid? propertyTypeId,
        int? minRentPrice, int? maxRentPrice,
        int? minSalePrice, int? maxSalePrice,
        int? minArea, int? maxArea,
        int? minRooms, int? maxRooms,
        int? minBathrooms, int? maxBathrooms,
        string? userId,
        string language)
        {
            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                query = query.Where(p => p.UserId == userId || p.BusinessOwnerId == userId);
            }


            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice))
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice))
                    );
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxArea.Value);
            }

            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxRooms.Value);
            }

            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxBathrooms.Value);
            }

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    FALLicenseNumber = p.FALLicenseNumber,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesByBrokerAsync(
        int? purpose, Guid? categoryId, Guid? propertyTypeId,
        int? minRentPrice, int? maxRentPrice,
        int? minSalePrice, int? maxSalePrice,
        int? minArea, int? maxArea,
        int? minRooms, int? maxRooms,
        int? minBathrooms, int? maxBathrooms,
        string? userId,
        string language)
        {
            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(p => p.UserId == userId);  // تصفية على أساس الوسيط (البروكر)

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice))
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice))
                    );
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxArea.Value);
            }

            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxRooms.Value);
            }

            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxBathrooms.Value);
            }

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    FALLicenseNumber = p.FALLicenseNumber,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }





        //New Fields
        public async Task<ResponseDto<List<PropertyLiteForAdminDto>>> GetAllPropertiesForAdminAsync(
            string? UserId, int? purpose, Guid? categoryId, Guid? propertyTypeId,
            int? minRentPrice, int? maxRentPrice,
            int? minSalePrice, int? maxSalePrice,
            int? minArea, int? maxArea,
            int? minRooms, int? maxRooms,
            int? minBathrooms, int? maxBathrooms,
            string language)
        {
            var lang = (language ?? "ar").ToLowerInvariant();

            var query = _context.Properties
                .Include(c=> c.User)
                .ThenInclude(c=> c.FAL_Certificates)
                .Where(p => !p.IsDeleted && p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(UserId))
                query = query.Where(p => p.UserId == UserId || p.BusinessOwnerId == UserId);

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            // فلاتر السعر تبقى كما هي (حقول رقمية فعلًا)
            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) &&
                         (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice)));
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) &&
                         (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice)));
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            // ⛔️ لا تعمل Convert/Parse داخل SQL. أرجِع نصوصًا ثم حوّلها بعد الجلب.
            var list = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new
                {
                    p.Id,
                    p.Purpose,
                    p.CategoryId,
                    PropertyTypeNameAr = p.PropertyType.PropertyTypeNameAr,
                    PropertyTypeNameEn = p.PropertyType.PropertyTypeNameEn,
                    CityNameAr = p.City.CityNameAr,
                    CityNameEn = p.City.CityNameEn,
                    DistrictNameAr = p.District.DistrictNameAr,
                    DistrictNameEn = p.District.DistrictNameEn,
                    p.DistrictId,
                    p.Latitude,
                    p.Longitude,
                    p.RentMonthlyPrice,
                    p.RentYearlyPrice,
                    p.SalePrice,
                    p.FALLicenseNumber,
                    p.IsNegotiable,
                    p.IsFeatured,
                    p.PurchasePaymentType,
                    p.IsActive,
                    p.IsDeleted,
                    p.PropertyStatusId,

                    // خذ اسم الملف فقط — بناء الرابط لاحقًا
                    MainImageFileName = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),

                    // خذ القيم كنصوص
                    RoomsStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),

                    BathroomsStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),

                    AreaStr = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => a.Value)
                        .FirstOrDefault(),
                })
                .ToListAsync();

            // محوّل آمن إلى int? يتعامل مع "369.38" و "369,38"
            static int? SafeToInt(string? s)
            {
                if (string.IsNullOrWhiteSpace(s)) return null;

                s = s.Trim();

                // جرب Invariant أولًا (.)
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d1))
                    return (int?)Math.Round(d1, MidpointRounding.AwayFromZero);

                // جرب الثقافة الحالية (قد تكون ,)
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out var d2))
                    return (int?)Math.Round(d2, MidpointRounding.AwayFromZero);

                // محاولة أخيرة: استبدل الفاصلة بنقطة
                var s2 = s.Replace(',', '.');
                if (decimal.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out var d3))
                    return (int?)Math.Round(d3, MidpointRounding.AwayFromZero);

                return null;
            }

            var result = new List<PropertyLiteForAdminDto>(list.Count);

            foreach (var x in list)
            {
                var rooms = SafeToInt(x.RoomsStr);
                var bathrooms = SafeToInt(x.BathroomsStr);
                var area = SafeToInt(x.AreaStr);

                // طبّق فلاتر min/max بعد التحويل (in-memory) — الأنواع تبقى int?
                if (minArea.HasValue && (!area.HasValue || area.Value < minArea.Value)) continue;
                if (maxArea.HasValue && (area.HasValue && area.Value > maxArea.Value)) continue;
                if (minRooms.HasValue && (!rooms.HasValue || rooms.Value < minRooms.Value)) continue;
                if (maxRooms.HasValue && (rooms.HasValue && rooms.Value > maxRooms.Value)) continue;
                if (minBathrooms.HasValue && (!bathrooms.HasValue || bathrooms.Value < minBathrooms.Value)) continue;
                if (maxBathrooms.HasValue && (bathrooms.HasValue && bathrooms.Value > maxBathrooms.Value)) continue;

                var dto = new PropertyLiteForAdminDto
                {
                    Id = x.Id,
                    Purpose = lang.StartsWith("ar") ? (x.Purpose == 1 ? "إيجار" : "بيع") : (x.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName =
                        x.CategoryId == AppConstants.ResidentialCategoryId
                            ? (lang.StartsWith("ar") ? "سكني" : "Residential")
                            : (lang.StartsWith("ar") ? "تجاري" : "Commercial"),
                    PropertyTypeName = lang.StartsWith("ar") ? x.PropertyTypeNameAr : x.PropertyTypeNameEn,
                    City = lang.StartsWith("ar") ? x.CityNameAr : x.CityNameEn,
                    District = lang.StartsWith("ar") ? x.DistrictNameAr : x.DistrictNameEn,
                    DistrictId = x.DistrictId,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,

                    RentMonthlyPrice = x.RentMonthlyPrice,
                    RentYearlyPrice = x.RentYearlyPrice,
                    SalePrice = x.SalePrice,
                    FALLicenseNumber = x.FALLicenseNumber,
                    IsNegotiable = x.IsNegotiable,
                    IsFeatured = x.IsFeatured,

                    PurchasePaymentType = lang.StartsWith("ar")
                        ? (x.PurchasePaymentType == 1 ? "نقدي"
                          : x.PurchasePaymentType == 2 ? "تمويل عقاري"
                          : x.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (x.PurchasePaymentType == 1 ? "Cash"
                          : x.PurchasePaymentType == 2 ? "Financing"
                          : x.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    PropertyStatusId = x.PropertyStatusId,
                    PropertyStatusName = lang.StartsWith("ar")
                        ? (x.PropertyStatusId == 0 ? "تحت المراجعة"
                          : x.PropertyStatusId == 1 ? "مقبول"
                          : x.PropertyStatusId == 2 ? "مرفوض" : "غير محدد")
                        : (x.PropertyStatusId == 0 ? "Under Review"
                          : x.PropertyStatusId == 1 ? "Approved"
                          : x.PropertyStatusId == 2 ? "Rejected" : "Unknown"),

                    MainImage = string.IsNullOrWhiteSpace(x.MainImageFileName)
                        ? null
                        : AppUrlHelper.GetPropertyImageUrl(x.MainImageFileName),

                    NumberOfRooms = rooms,
                    NumberOfBathrooms = bathrooms,
                    PropertyArea = area
                };

                dto.Price = lang.StartsWith("ar")
                    ? (x.Purpose == 1
                        ? (x.RentMonthlyPrice.HasValue && x.RentYearlyPrice.HasValue
                            ? $"سعر الإيجار: الشهري: {x.RentMonthlyPrice} ر.س | السنوي: {x.RentYearlyPrice} ر.س"
                            : x.RentMonthlyPrice.HasValue
                                ? $"الإيجار الشهري: {x.RentMonthlyPrice} ر.س"
                                : x.RentYearlyPrice.HasValue
                                    ? $"الإيجار السنوي: {x.RentYearlyPrice} ر.س"
                                    : "غير متوفر")
                        : $"السعر: {(x.SalePrice.HasValue ? $"{x.SalePrice} ر.س" : "غير متوفر")}")
                    : (x.Purpose == 1
                        ? (x.RentMonthlyPrice.HasValue && x.RentYearlyPrice.HasValue
                            ? $"Rent Price: Monthly: {x.RentMonthlyPrice} SAR | Yearly: {x.RentYearlyPrice} SAR"
                            : x.RentMonthlyPrice.HasValue
                                ? $"Monthly Rent: {x.RentMonthlyPrice} SAR"
                                : x.RentYearlyPrice.HasValue
                                    ? $"Yearly Rent: {x.RentYearlyPrice} SAR"
                                    : "Not Available")
                        : $"Price: {(x.SalePrice.HasValue ? $"{x.SalePrice} SAR" : "Not Available")}");

                result.Add(dto);
            }

            return new ResponseDto<List<PropertyLiteForAdminDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = result
            };
        }




        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetAllPropertiesPAsync(
        string? UserId, int? purpose, Guid? categoryId, Guid? propertyTypeId,
        int? minRentPrice, int? maxRentPrice,
        int? minSalePrice, int? maxSalePrice,
        int? minArea, int? maxArea,
        int? minRooms, int? maxRooms,
        int? minBathrooms, int? maxBathrooms,int? CityId, int? DistrictId,
        string language)
        {
            var query = _context.Properties
                .Include(c=> c.PropertyMedia)
                .Include(c=> c.User)
                .ThenInclude(c=> c.FAL_Certificates)
                .Where(p => !p.IsDeleted && p.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(UserId))
            {
                query = query.Where(p => p.UserId == UserId || p.BusinessOwnerId == UserId);
            }


            if (DistrictId.HasValue && DistrictId.Value>0)
                query = query.Where(p => p.DistrictId == DistrictId.Value);

            if (CityId.HasValue && CityId.Value > 0)
                query = query.Where(p => p.CityId == CityId.Value);
            if (purpose.HasValue && purpose.Value > 0)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue && categoryId.Value!= Guid.Empty)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue && propertyTypeId.Value != Guid.Empty)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice))
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice))
                    );
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxArea.Value);
            }

            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxRooms.Value);
            }

            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxBathrooms.Value);
            }

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    PurposeType= p.Purpose,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    FALLicenseNumber = $"{p.FALLicenseNumber} - {(p.User!=null && p.User.FAL_Certificates.Count(c=> !c.IsDeleted)>0? p.User.FAL_Certificates.FirstOrDefault(c=> !c.IsDeleted).CertificateNumber:"")}",
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = p.PropertyMedia.Where(m => m.IsMain && !m.IsDeleted)
                    .Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                    Images = p.PropertyMedia.Count(c=> !c.IsDeleted),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }


        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredFeaturedPropertiesAsync(
        int? purpose, Guid? categoryId, Guid? propertyTypeId,
        int? minRentPrice, int? maxRentPrice,
        int? minSalePrice, int? maxSalePrice,
        int? minArea, int? maxArea,
        int? minRooms, int? maxRooms,
        int? minBathrooms, int? maxBathrooms,
        string language)
        {
            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive && p.IsFeatured)
                .AsQueryable();

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1)
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice))
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        ((!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice))
                    );
                }
            }
            else if (purpose == 2)
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxArea.Value);
            }

            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxRooms.Value);
            }

            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value)).FirstOrDefault() <= maxBathrooms.Value);
            }

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyLiteDto
                {
                    Id = p.Id,
                    Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                    PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                    DistrictId = p.DistrictId,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    //New Fields
                    RentMonthlyPrice = p.RentMonthlyPrice,
                    RentYearlyPrice = p.RentYearlyPrice,
                    SalePrice = p.SalePrice,
                    FALLicenseNumber = p.FALLicenseNumber,
                    IsNegotiable = p.IsNegotiable,
                    IsFeatured = p.IsFeatured,
                    PurchasePaymentType = language.ToLower() == "ar"
                        ? (p.PurchasePaymentType == 1 ? "نقدي" :
                           p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                           p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                        : (p.PurchasePaymentType == 1 ? "Cash" :
                           p.PurchasePaymentType == 2 ? "Financing" :
                           p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                    MainImage = _context.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),
                    NumberOfRooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    NumberOfBathrooms = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    PropertyArea = _context.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),
                    // السعر بصياغة محسنة
                    Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
                })
                .ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetAllFeaturedPropertiesAsync(string language)
        {
            var featuredPropertiesQuery = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive && p.IsFeatured)
                .OrderByDescending(p => p.CreatedAt)
                .AsQueryable();

            var properties = await featuredPropertiesQuery.Select(p => new PropertyLiteDto
            {
                Id = p.Id,
                Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                    ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                    : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                DistrictId = p.DistrictId,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                IsFeatured = p.IsFeatured,
                //New Fields
                RentMonthlyPrice = p.RentMonthlyPrice,
                RentYearlyPrice = p.RentYearlyPrice,
                SalePrice = p.SalePrice,
                FALLicenseNumber = p.FALLicenseNumber,
                IsNegotiable = p.IsNegotiable,
                PurchasePaymentType = language.ToLower() == "ar"
                    ? (p.PurchasePaymentType == 1 ? "نقدي" :
                       p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                       p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                    : (p.PurchasePaymentType == 1 ? "Cash" :
                       p.PurchasePaymentType == 2 ? "Financing" :
                       p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => m.FileName)
                    .FirstOrDefault(),
                NumberOfRooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                NumberOfBathrooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                PropertyArea = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                // السعر بصياغة محسنة
                Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
            }).ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        // New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFeaturedPropertiesAsync(string language)
        {
            var featuredPropertiesQuery = _context.Properties
                .Include(c=> c.PropertyMedia)
                .Where(p => !p.IsDeleted && p.IsActive && p.IsFeatured && p.PropertyStatusId == 1)
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .AsQueryable();

            var properties = await featuredPropertiesQuery.Select(p => new PropertyLiteDto
            {
                Id = p.Id,
                Purpose = language.ToLower() == "ar" ? (p.Purpose == 1 ? "إيجار" : "بيع") : (p.Purpose == 1 ? "Rent" : "Sale"),
                PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                    ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                    : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),
                PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,
                City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                DistrictId = p.DistrictId,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                IsFeatured = p.IsFeatured,

                //New Fields
                RentMonthlyPrice = p.RentMonthlyPrice,
                RentYearlyPrice = p.RentYearlyPrice,
                SalePrice = p.SalePrice,
                FALLicenseNumber = p.FALLicenseNumber,
                IsNegotiable = p.IsNegotiable,
                CreatedOn = p.CreatedAt.Value.ToString("dd-MM-yyyy",new CultureInfo(language).DateTimeFormat),
                PurchasePaymentType = language.ToLower() == "ar"
                    ? (p.PurchasePaymentType == 1 ? "نقدي" :
                       p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                       p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "")
                    : (p.PurchasePaymentType == 1 ? "Cash" :
                       p.PurchasePaymentType == 2 ? "Financing" :
                       p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),
                MainImage = p.PropertyMedia.Select(m => AppUrlHelper.GetPropertyImageUrl(m.FileName))
                    .FirstOrDefault(),
                Images = p.PropertyMedia.Count(),
                NumberOfRooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                NumberOfBathrooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                PropertyArea = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),
                // السعر بصياغة محسنة
                Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")
            }).ToListAsync();

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        // ----- Step One: Create the draft property record -----
        public async Task<ResponseDto<object>> CreatePropertyStepOneAsync(CreatePropertyStepOneDto dto, string language)
        {

            if (dto.Latitude == null || dto.Longitude == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "خطأ: الإحداثيات غير موجودة"
                };
            }

            var location = new NetTopologySuite.Geometries.Point(dto.Longitude.Value, dto.Latitude.Value) { SRID = 4326 };

            // Build the spatial Point (Note: use (Longitude, Latitude))
            //var location = new NetTopologySuite.Geometries.Point((double)dto.Longitude, (double)dto.Latitude) { SRID = 4326 };

            var property = new Property
            {
                UserId = dto.UserId,
                Purpose = dto.Purpose,
                RentType = dto.RentType,
                RentMonthlyPrice = dto.RentMonthlyPrice,
                RentYearlyPrice = dto.RentYearlyPrice,
                SaleType = dto.SaleType,
                SalePrice = dto.SalePrice,
                PurchasePaymentType = dto.PurchasePaymentType,
                AuctionStartPrice = dto.AuctionStartPrice,
                AuctionMaxPrice = dto.AuctionMaxPrice,
                AuctionStartDate = dto.AuctionStartDate ?? DateTime.UtcNow, // إذا لم يتم إدخال قيمة، استخدم التاريخ الحالي
                AuctionDurationDays = dto.AuctionDurationDays,
                IsNegotiable = dto.IsNegotiable,
                CityId = dto.CityId,
                DistrictId = dto.DistrictId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                GoogleDistrict = dto.GoogleDistrict,
                Location = location,
                IsDraft = dto.IsDraft,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = false
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepOneCompleted", language),
                Data = new { PropertyId = property.Id } // إرجاع الـ ID داخل Data
            };

        }

        // ----- Helper: Update Dynamic Attributes -----
        private async Task UpdateDynamicAttributesAsync(long propertyId, List<PropertyAttributeValueDto> attributeDtos)
        {
            var existingValues = await _context.PropertyAttributeValues
                .Where(pav => pav.PropertyId == propertyId)
                .ToListAsync(); // Load into List instead of Dictionary

            var updatedValues = new List<PropertyAttributeValue>();
            var newValues = new List<PropertyAttributeValue>();

            foreach (var dto in attributeDtos)
            {
                var existing = existingValues.FirstOrDefault(e => e.PropertyAttributeId == dto.PropertyAttributeId);
                if (existing != null)
                {
                    existing.Value = dto.Value; // Update existing value
                    existing.UpdatedAt = DateTime.UtcNow;   // ← Set UpdatedAt
                    updatedValues.Add(existing);
                }
                else
                {
                    newValues.Add(new PropertyAttributeValue
                    {
                        PropertyId = propertyId,
                        PropertyAttributeId = dto.PropertyAttributeId,
                        Value = dto.Value,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsDeleted = false,
                        DeletedAt = null
                    });
                }
            }

            _context.PropertyAttributeValues.UpdateRange(updatedValues);
            if (newValues.Any())
                await _context.PropertyAttributeValues.AddRangeAsync(newValues);

            await _context.SaveChangesAsync();
        }

        private async Task UpdatePropertyFeaturesAsync(long propertyId, List<PropertyFeatureValueDto> featureDtos)
        {
            var existingFeatures = await _context.PropertyFeatureValues
                .Where(pfv => pfv.PropertyId == propertyId)
                .ToListAsync(); // Fetch as a List

            var updatedFeatures = new List<PropertyFeatureValue>();
            var newFeatures = new List<PropertyFeatureValue>();

            foreach (var dto in featureDtos)
            {
                var existing = existingFeatures.FirstOrDefault(f => f.PropertyFeatureId == dto.PropertyFeatureId);
                if (existing != null)
                {
                    existing.Value = dto.Value; // Update existing value
                    existing.UpdatedAt = DateTime.UtcNow; // ← bump UpdatedAt
                    updatedFeatures.Add(existing);
                }
                else
                {
                    newFeatures.Add(new PropertyFeatureValue
                    {
                        Id = 0,
                        PropertyId = propertyId,
                        PropertyFeatureId = dto.PropertyFeatureId,
                        Value = dto.Value,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsDeleted = false,
                        DeletedAt = null
                    });
                }
            }

            _context.PropertyFeatureValues.UpdateRange(updatedFeatures);
            if (newFeatures.Any())
                await _context.PropertyFeatureValues.AddRangeAsync(newFeatures);

            await _context.SaveChangesAsync();
        }


        // ----- Step Two: Update category, type, dynamic attributes, boundaries, and commercial registration
        public async Task<ResponseDto<object>> UpdatePropertyStepTwoAsync(CreatePropertyStepTwoDto dto, string language)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == dto.PropertyId && p.IsDraft);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            // Update category and type.
            property.CategoryId = dto.PropertyCategoryId;
            property.PropertyTypeId = dto.PropertyTypeId;

            // Update dynamic attributes if provided.
            if (dto.PropertyAttributes != null && dto.PropertyAttributes.Count > 0)
            {
                await UpdateDynamicAttributesAsync(property.Id, dto.PropertyAttributes);
            }

            property.NorthBoundaryType = dto.NorthBoundaryType;
            property.NorthBoundaryValue = dto.NorthBoundaryValue;

            property.SouthBoundaryType = dto.SouthBoundaryType;
            property.SouthBoundaryValue = dto.SouthBoundaryValue;

            property.EastBoundaryType = dto.EastBoundaryType;
            property.EastBoundaryValue = dto.EastBoundaryValue;

            property.WestBoundaryType = dto.WestBoundaryType;
            property.WestBoundaryValue = dto.WestBoundaryValue;

            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepTwoCompleted", language)
            };
        }

        // ----- Step Three: Update property features -----
        public async Task<ResponseDto<object>> UpdatePropertyStepThreeAsync(CreatePropertyStepThreeDto dto, string language)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId && p.IsDraft);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            // Update PropertyFeatures
            if (dto.PropertyFeatures != null && dto.PropertyFeatures.Count > 0)
            {
                await UpdatePropertyFeaturesAsync(property.Id, dto.PropertyFeatures);
            }

            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepThreeCompleted", language)
            };
        }

        // ----- Step Four: Update property media -----     
        public async Task<ResponseDto<object>> UpdatePropertyStepFourAsync(CreatePropertyStepFourDto dto, IFormFile? mediaFile, string language)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId && p.IsDraft);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            if (mediaFile == null || mediaFile.Length == 0)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoMediaFileProvided", language)
                };
            }

            // 🔹 استخدم `_mediaStorageService` بدلًا من `new PropertyMediaStorageService()`
            var fileResponse = await _mediaStorageService.SavePropertyMediaAsync(mediaFile, property.Id);

            // 🔹 التحقق مما إذا كانت العملية ناجحة
            if (!fileResponse.IsSuccess || string.IsNullOrEmpty(fileResponse.Data))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("FileUploadFailed", language)
                };
            }

            // 🔹 استخراج اسم الملف
            string filePath = fileResponse.Data;
            string fileName = Path.GetFileName(filePath);

            var media = new PropertyMedia
            {
                PropertyId = property.Id,
                FileType = dto.FileType,
                FileName = filePath,
                UploadedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsMain = dto.IsMain,
                SortOrder = dto.SortOrder,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.PropertyMedia.Add(media);
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepFourCompleted", language),
                Data = new
                {
                    FileName = fileName
                }
            };
        }


        // ----- Step Five: Update additional details and featured info -----
        public async Task<ResponseDto<object>> UpdatePropertyStepFiveAsync(CreatePropertyStepFiveDto dto, string language)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId && p.IsDraft);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            property.IsFeatured = dto.IsFeatured;
            property.FALLicenseNumber = dto.FALLicenseNumber;
            property.AdditionalDetails = dto.AdditionalDetails ?? "N/A"; // القيمة الافتراضية في حال كانت `null
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("StepFiveCompleted", language)
            };
        }

        // ----- Step Six: Finalize property -----
        public async Task<ResponseDto<object>> FinalizePropertyAsync(CreatePropertyFinalizeDto dto, string language)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("DraftPropertyNotFound", language)
                };
            }

            //  التحقق مما إذا كان العقار مكتمل البيانات قبل الإتمام
            if (property.CategoryId == null || property.PropertyTypeId == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PropertyIncomplete", language)
                };
            }

            // Finalize: mark as not draft and active.
            property.IsDraft = false; // Expected to be false
            property.PropertyStatusId = AppConstants.UnderReviewStatusId;
            property.IsActive = true;
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFinalized", language)
            };
        }

        public async Task<ResponseDto<List<PropertyTypeDto>>> GetPropertyTypesByCategoryAsync(Guid? propertyCategoryId, string language)
        {
            var propertyTypes = _context.PropertyTypes
                .Where(pt=> !pt.IsDeleted)
                .AsQueryable();

            if (propertyCategoryId.HasValue)
                propertyTypes = propertyTypes.Where(c => c.CategoryId == propertyCategoryId.Value);

            var _result = await propertyTypes
                .OrderBy(pt => pt.SortOrder)
                .Select(pt => new PropertyTypeDto
                {
                    PropertyTypeId = pt.Id,
                    PropertyTypeName = language.ToLower() == "ar" ? pt.PropertyTypeNameAr : pt.PropertyTypeNameEn
                }).ToListAsync();

            if (_result == null || _result.Count == 0)
            {
                return new ResponseDto<List<PropertyTypeDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyTypesFound", language),
                    Data = new List<PropertyTypeDto>()
                };
            }

            return new ResponseDto<List<PropertyTypeDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyTypesFetched", language),
                Data = _result
            };
        }


        public async Task<ResponseDto<List<PropertyAttributeDto>>> GetPropertyAttributesByTypeAsync(Guid propertyCategoryId, Guid propertyTypeId, string language)
        {
            bool isArabic = language.ToLower() == "ar";

            var mappings = await _context.PropertyAttributeMappings
                .Include(m => m.PropertyAttribute)
                .Where(m => m.PropertyCategoryId == propertyCategoryId && m.PropertyTypeId == propertyTypeId)
                .OrderBy(m => m.SortOrder)
                .Select(m => new PropertyAttributeDto
                {
                    PropertyAttributeId = m.PropertyAttribute.Id,
                    PropertyAttributeName = isArabic ? m.PropertyAttribute.PropertyAttributeNameAr : m.PropertyAttribute.PropertyAttributeNameEn,
                    PropertyAttributeType = m.PropertyAttribute.PropertyAttributeType,
                    PropertyAttributeUnit = isArabic ? m.PropertyAttribute.PropertyAttributeUnitAr : m.PropertyAttribute.PropertyAttributeUnitEn,
                    PropertyAttributeOptions = isArabic ? m.PropertyAttribute.PropertyAttributeOptionsAr : m.PropertyAttribute.PropertyAttributeOptionsEn,
                    PropertyAttributeDescriptions = isArabic ? m.PropertyAttribute.PropertyAttributeDescriptionsAr : m.PropertyAttribute.PropertyAttributeDescriptionsEn,
                    IsRequired = m.IsRequired
                })
                .ToListAsync();

            if (mappings.Count == 0)
            {
                return new ResponseDto<List<PropertyAttributeDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyAttributesFound", language),
                    Data = new List<PropertyAttributeDto>()
                };
            }

            return new ResponseDto<List<PropertyAttributeDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributesFetched", language),
                Data = mappings
            };
        }

        public async Task<ResponseDto<List<PropertyFeatureDto>>> GetPropertyFeaturesByTypeAsync(Guid propertyCategoryId, Guid propertyTypeId, string language)
        {
            bool isArabic = language.ToLower() == "ar";

            var mappings = await _context.PropertyFeatureMappings
                .Include(m => m.PropertyFeature)
                .Where(m => m.PropertyCategoryId == propertyCategoryId && m.PropertyTypeId == propertyTypeId)
                .OrderBy(m => m.SortOrder)
                .Select(m => new PropertyFeatureDto
                {
                    PropertyFeatureId = m.PropertyFeature.Id,
                    PropertyFeatureName = isArabic ? m.PropertyFeature.PropertyFeatureNameAr : m.PropertyFeature.PropertyFeatureNameEn,
                    PropertyFeatureType = m.PropertyFeature.PropertyFeatureType,
                    PropertyFeatureUnit = isArabic ? m.PropertyFeature.PropertyFeatureUnitAr : m.PropertyFeature.PropertyFeatureUnitEn,
                    PropertyFeatureOptions = isArabic ? m.PropertyFeature.PropertyFeatureOptionsAr : m.PropertyFeature.PropertyFeatureOptionsEn,
                    PropertyFeatureDescriptions = isArabic ? m.PropertyFeature.PropertyFeatureDescriptionsAr : m.PropertyFeature.PropertyFeatureDescriptionsEn,
                    IsRequired = m.IsRequired
                })
                .ToListAsync();

            if (mappings.Count == 0)
            {
                return new ResponseDto<List<PropertyFeatureDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyFeaturesFound", language),
                    Data = new List<PropertyFeatureDto>()
                };
            }

            return new ResponseDto<List<PropertyFeatureDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeaturesFetched", language),
                Data = mappings
            };
        }
     
        public async Task<ResponseDto<List<CityDto>>> GetCitiesAsync(string language)
        {
            var cities = await _context.Cities
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.SortOrder)
                .Select(c => new CityDto
                {
                    CityId = c.Id,
                    CityName = language.ToLower() == "ar" ? c.CityNameAr : c.CityNameEn,
                    SortOrder = c.SortOrder
                })
                .ToListAsync();

            if (cities == null || cities.Count == 0)
            {
                return new ResponseDto<List<CityDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoCitiesFound", language),
                    Data = new List<CityDto>()
                };
            }

            return new ResponseDto<List<CityDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("CitiesFetched", language),
                Data = cities
            };
        }
        #region By Ahmad Sous
        public async Task<ResponseDto<List<CityDto>>> GetCitiesAsync(string Key,string language)
        {
            var cities = _context.Cities
                .Where(c => !c.IsDeleted);

            cities = cities.Where(c => c.CityNameEn.ToLower().Contains(Key.ToLower()) || c.CityNameAr.ToLower().Contains(Key.ToLower()));

            var _returns =await cities
                .OrderBy(c => c.SortOrder)
                .Select(c => new CityDto
                {
                    CityId = c.Id,
                    CityName = language.ToLower() == "ar" ? c.CityNameAr : c.CityNameEn,
                    SortOrder = 0
                })
                .ToListAsync();

            var _Districts = _context.Districts
                .Include(c=> c.City)
                .Where(c => !c.IsDeleted);

            _Districts = _Districts.Where(c => c.DistrictNameEn.ToLower().Contains(Key.ToLower()) || c.DistrictNameAr.ToLower().Contains(Key.ToLower()));

            _returns.AddRange(await _Districts
               .OrderBy(c => c.SortOrder)
               .Select(c => new CityDto
               {
                   CityId = c.CityId,
                   CityName = language.ToLower() == "ar" ? $"{c.City.CityNameAr} - {c.DistrictNameAr}" : $"{c.City.CityNameEn} - {c.DistrictNameEn}",
                   SortOrder = c.Id
               }).ToListAsync());

            if (_returns == null || _returns.Count == 0)
            {
                return new ResponseDto<List<CityDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoCitiesFound", language),
                    Data = new List<CityDto>()
                };
            }

            return new ResponseDto<List<CityDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("CitiesFetched", language),
                Data = _returns
            };
        }

        public async Task<ResponseDto<List<DistrictDto>>> GetDistrictsByCityAsync(int cityId, string language)
        {
            var districts = await _context.Districts
                .Where(d => (cityId == -1 || d.CityId == cityId) && !d.IsDeleted)
                .OrderBy(d => d.SortOrder)
                .Select(d => new DistrictDto
                {
                    DistrictId = d.Id,
                    DistrictName = language.ToLower() == "ar" ? d.DistrictNameAr : d.DistrictNameEn,
                    SortOrder = d.SortOrder
                })
                .ToListAsync();

            if (districts == null || districts.Count == 0)
            {
                return new ResponseDto<List<DistrictDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoDistrictsFound", language),
                    Data = new List<DistrictDto>()
                };
            }

            return new ResponseDto<List<DistrictDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("DistrictsFetched", language),
                Data = districts
            };
        }

        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> MapAsync(
            int? purpose, Guid? categoryId, Guid? propertyTypeId,
            int? minRentPrice, int? maxRentPrice,
            int? minSalePrice, int? maxSalePrice,
            int? minArea, int? maxArea,
            int? minRooms, int? maxRooms,
            int? minBathrooms, int? maxBathrooms,
            string language
        )
        {
            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive && p.ReviewStatus == ModerationStatus.Approved && p.PropertyStatusId == AppConstants.ApprovedStatusId)
                .AsQueryable();

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1) // ✅ الفلترة بناءً على الإيجار
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice)
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice)
                    );
                }
            }
            else if (purpose == 2) //  الفلترة بناءً على البيع
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            //  تصفية العقارات بناءً على المساحة من PropertyAttributeValues
            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxArea.Value);
            }

            //  تصفية العقارات بناءً على عدد الغرف من PropertyAttributeValues
            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxRooms.Value);
            }

            //  تصفية العقارات بناءً على عدد الحمامات من PropertyAttributeValues
            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxBathrooms.Value);
            }



            var properties = await query.Select(p => new PropertyLiteDto
            {
                Id = p.Id,

                // ✅ الغرض (Purpose) مع مراعاة اللغة
                Purpose = language.ToLower() == "ar" ?
                    (p.Purpose == 1 ? "إيجار" : "بيع") :
                    (p.Purpose == 1 ? "Rent" : "Sale"),

                // ✅ تصنيف العقار (PropertyCategoryName) مع مراعاة اللغة
                PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                    ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                    : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),

                // ✅ نوع العقار (PropertyTypeName) مع مراعاة اللغة
                PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,

                // ✅ اسم المدينة والحي مع مراعاة اللغة
                City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                DistrictId = p.District.Id,

                Latitude = p.Latitude,
                Longitude = p.Longitude,
                IsFeatured = p.IsFeatured,

                // ✅ نوع الدفع عند الشراء (تم استبدال "أقساط" بـ "تمويل")
                PurchasePaymentType = language.ToLower() == "ar" ?
                (p.PurchasePaymentType == 1 ? "نقدي" :
                p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "") :
                (p.PurchasePaymentType == 1 ? "Cash" :
                p.PurchasePaymentType == 2 ? "Financing" :
                p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                // ✅ الصورة الرئيسية
                MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => m.FileName)
                    .FirstOrDefault(),

                // ✅ عدد الغرف
                NumberOfRooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                // ✅ عدد الحمامات
                NumberOfBathrooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                // ✅ مساحة العقار
                PropertyArea = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                //New Fields
                RentMonthlyPrice = p.RentMonthlyPrice,
                RentYearlyPrice = p.RentYearlyPrice,
                SalePrice = p.SalePrice,
                FALLicenseNumber = p.FALLicenseNumber,
                IsNegotiable = p.IsNegotiable,

                // ✅ تحديد السعر مع صياغة مناسبة
                Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")

            }).ToListAsync();

            if (properties == null || properties.Count == 0)
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }
        #endregion
        //New Fields
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesAsync(
            int? purpose, Guid? categoryId, Guid? propertyTypeId,
            int? minRentPrice, int? maxRentPrice,
            int? minSalePrice, int? maxSalePrice,
            int? minArea, int? maxArea,
            int? minRooms, int? maxRooms,
            int? minBathrooms, int? maxBathrooms,
            string language
        )
        {
            var query = _context.Properties
                .Where(p => !p.IsDeleted && p.IsActive)
                .AsQueryable();

            if (purpose.HasValue)
                query = query.Where(p => p.Purpose == purpose.Value);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (propertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == propertyTypeId.Value);

            if (purpose == 1) // ✅ الفلترة بناءً على الإيجار
            {
                if (minRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice >= minRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) >= minRentPrice)
                    );
                }

                if (maxRentPrice.HasValue)
                {
                    query = query.Where(p =>
                        (p.RentYearlyPrice.HasValue && p.RentYearlyPrice > 0 && p.RentYearlyPrice <= maxRentPrice) ||
                        (!p.RentYearlyPrice.HasValue || p.RentYearlyPrice == 0) && (p.RentMonthlyPrice.HasValue && (p.RentMonthlyPrice * 12) <= maxRentPrice)
                    );
                }
            }
            else if (purpose == 2) //  الفلترة بناءً على البيع
            {
                if (minSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice >= minSalePrice);
                if (maxSalePrice.HasValue)
                    query = query.Where(p => p.SalePrice <= maxSalePrice);
            }

            //  تصفية العقارات بناءً على المساحة من PropertyAttributeValues
            if (minArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxArea.Value);
            }

            //  تصفية العقارات بناءً على عدد الغرف من PropertyAttributeValues
            if (minRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minRooms.Value);
            }

            if (maxRooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxRooms.Value);
            }

            //  تصفية العقارات بناءً على عدد الحمامات من PropertyAttributeValues
            if (minBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() >= minBathrooms.Value);
            }

            if (maxBathrooms.HasValue)
            {
                query = query.Where(p => _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => (int?)Convert.ToInt32(a.Value))
                    .FirstOrDefault() <= maxBathrooms.Value);
            }



            var properties = await query.Select(p => new PropertyLiteDto
            {
                Id = p.Id,

                // ✅ الغرض (Purpose) مع مراعاة اللغة
                Purpose = language.ToLower() == "ar" ?
                    (p.Purpose == 1 ? "إيجار" : "بيع") :
                    (p.Purpose == 1 ? "Rent" : "Sale"),

                // ✅ تصنيف العقار (PropertyCategoryName) مع مراعاة اللغة
                PropertyCategoryName = p.CategoryId == AppConstants.ResidentialCategoryId
                    ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                    : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),

                // ✅ نوع العقار (PropertyTypeName) مع مراعاة اللغة
                PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,

                // ✅ اسم المدينة والحي مع مراعاة اللغة
                City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,
                DistrictId = p.District.Id,

                Latitude = p.Latitude,
                Longitude = p.Longitude,
                IsFeatured = p.IsFeatured,

                // ✅ نوع الدفع عند الشراء (تم استبدال "أقساط" بـ "تمويل")
                PurchasePaymentType = language.ToLower() == "ar" ?
                (p.PurchasePaymentType == 1 ? "نقدي" :
                p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "") :
                (p.PurchasePaymentType == 1 ? "Cash" :
                p.PurchasePaymentType == 2 ? "Financing" :
                p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                // ✅ الصورة الرئيسية
                MainImage = _context.PropertyMedia
                    .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                    .Select(m => m.FileName)
                    .FirstOrDefault(),

                // ✅ عدد الغرف
                NumberOfRooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                // ✅ عدد الحمامات
                NumberOfBathrooms = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                // ✅ مساحة العقار
                PropertyArea = _context.PropertyAttributeValues
                    .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                    .Select(a => int.Parse(a.Value))
                    .FirstOrDefault(),

                //New Fields
                RentMonthlyPrice = p.RentMonthlyPrice,
                RentYearlyPrice = p.RentYearlyPrice,
                SalePrice = p.SalePrice,
                FALLicenseNumber = p.FALLicenseNumber,
                IsNegotiable = p.IsNegotiable,

                // ✅ تحديد السعر مع صياغة مناسبة
                Price = language.ToLower() == "ar"
                ? (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"سعر الإيجار: الشهري: {p.RentMonthlyPrice} ر.س | السنوي: {p.RentYearlyPrice} ر.س"
                        : p.RentMonthlyPrice.HasValue
                            ? $"الإيجار الشهري: {p.RentMonthlyPrice} ر.س"
                            : p.RentYearlyPrice.HasValue
                                ? $"الإيجار السنوي: {p.RentYearlyPrice} ر.س"
                                : "غير متوفر")
                    : $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}")
                : (p.Purpose == 1
                    ? (p.RentMonthlyPrice.HasValue && p.RentYearlyPrice.HasValue
                        ? $"Rent Price: Monthly: {p.RentMonthlyPrice} SAR | Yearly: {p.RentYearlyPrice} SAR"
                        : p.RentMonthlyPrice.HasValue
                            ? $"Monthly Rent: {p.RentMonthlyPrice} SAR"
                            : p.RentYearlyPrice.HasValue
                                ? $"Yearly Rent: {p.RentYearlyPrice} SAR"
                                : "Not Available")
                    : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}")

            }).ToListAsync();

            if (properties == null || properties.Count == 0)
            {
                return new ResponseDto<List<PropertyLiteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }

        public async Task<ResponseDto<List<string>>> GetPropertyMediaAsync(long propertyId, string language)
        {
            var mediaFiles = await _context.PropertyMedia
                .Where(m => m.PropertyId == propertyId && !m.IsDeleted)
                .OrderBy(m => m.SortOrder)
                .Select(m => m.FileName)
                .ToListAsync();

            if (mediaFiles == null || mediaFiles.Count == 0)
            {
                return new ResponseDto<List<string>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyMediaFound", language),
                    Data = new List<string>()
                };
            }

            return new ResponseDto<List<string>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyMediaFetched", language),
                Data = mediaFiles
            };
        }
        public async Task<ResponseDto<Dictionary<string, string>>> GetPropertyAttributesAsync(long propertyId, string language)
        {
            var attributes = await _context.PropertyAttributeValues
                .Where(a => a.PropertyId == propertyId)
                .ToListAsync();

            if (attributes == null || attributes.Count == 0)
            {
                return new ResponseDto<Dictionary<string, string>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyAttributesFound", language),
                    Data = new Dictionary<string, string>()
                };
            }

            var attributeNames = await _context.PropertyAttributes
                .Where(attr => attributes.Select(a => a.PropertyAttributeId).Contains(attr.Id))
                .ToDictionaryAsync(
                    attr => attr.Id,
                    attr => language.ToLower() == "ar" ? attr.PropertyAttributeNameAr : attr.PropertyAttributeNameEn
                );

            var result = attributes.ToDictionary(
                a => attributeNames.ContainsKey(a.PropertyAttributeId) ? attributeNames[a.PropertyAttributeId] : "Unknown",
                a => a.Value
            );

            return new ResponseDto<Dictionary<string, string>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyAttributesFetched", language),
                Data = result
            };
        }

        public async Task<ResponseDto<Dictionary<string, string>>> GetPropertyFeaturesAsync(long propertyId, string language)
        {
            var features = await _context.PropertyFeatureValues
                .Where(f => f.PropertyId == propertyId)
                .ToListAsync();

            if (features == null || features.Count == 0)
            {
                return new ResponseDto<Dictionary<string, string>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertyFeaturesFound", language),
                    Data = new Dictionary<string, string>()
                };
            }

            var featureNames = await _context.PropertyFeatures
                .Where(f => features.Select(feat => feat.PropertyFeatureId).Contains(f.Id))
                .ToDictionaryAsync(
                    f => f.Id,
                    f => language.ToLower() == "ar" ? f.PropertyFeatureNameAr : f.PropertyFeatureNameEn
                );

            var result = features.ToDictionary(
                f => featureNames.ContainsKey(f.PropertyFeatureId) ? featureNames[f.PropertyFeatureId] : "Unknown",
                f => f.Value
            );

            return new ResponseDto<Dictionary<string, string>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertyFeaturesFetched", language),
                Data = result
            };
        }
    }

}

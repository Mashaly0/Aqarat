using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _dbContext;

        public FavoriteService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseDto<bool>> IsPropertyFavoritedAsync(string userId, long propertyId, string language)
        {
            bool isFavorited = await _dbContext.Favorites
                .AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = isFavorited
                    ? LocalizationHelper.GetLocalizedMessage("FavoriteExists", language)
                    : LocalizationHelper.GetLocalizedMessage("FavoriteNotExists", language),
                Data = isFavorited
            };
        }


        public async Task<ResponseDto<object>> ToggleFavoriteAsync(ToggleFavoriteDto dto, string language)
        {
            var existingFavorite = await _dbContext.Favorites
                .FirstOrDefaultAsync(f => f.UserId == dto.UserId && f.PropertyId == dto.PropertyId);

            if (existingFavorite != null)
            {
                _dbContext.Favorites.Remove(existingFavorite);
                await _dbContext.SaveChangesAsync();

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("FavoriteRemoved", language)
                };
            }

            var newFavorite = new Favorite
            {
                UserId = dto.UserId,
                PropertyId = dto.PropertyId
            };

            _dbContext.Favorites.Add(newFavorite);
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("FavoriteAdded", language)
            };
        }

        public async Task<ResponseDto<List<PropertyLiteFavoriteDto>>> GetUserFavoritesAsync(string userId, string language)
        {
            var properties = await _dbContext.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.Property)
                .Where(p => !p.IsDeleted && p.IsActive)
                .Select(p => new PropertyLiteFavoriteDto
                {
                    Id = p.Id,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,

                    // ✅ الغرض (Purpose) مع مراعاة اللغة
                    Purpose = language.ToLower() == "ar" ?
                        (p.Purpose == 1 ? "إيجار" : "بيع") :
                        (p.Purpose == 1 ? "Rent" : "Sale"),


                    // ✅ نوع الدفع عند الشراء (تم استبدال "أقساط" بـ "تمويل")
                    PurchasePaymentType = language.ToLower() == "ar" ?
                    (p.PurchasePaymentType == 1 ? "نقدي" :
                    p.PurchasePaymentType == 2 ? "تمويل عقاري" :
                    p.PurchasePaymentType == 3 ? "نقدي + تمويل عقاري" : "") :
                    (p.PurchasePaymentType == 1 ? "Cash" :
                    p.PurchasePaymentType == 2 ? "Financing" :
                    p.PurchasePaymentType == 3 ? "Cash + Financing" : ""),

                    // ✅ تصنيف العقار مع مراعاة اللغة
                    PropertyCategoryName = p.CategoryId == Guid.Parse("10000000-0000-0000-0000-000000000001")
                        ? (language.ToLower() == "ar" ? "سكني" : "Residential")
                        : (language.ToLower() == "ar" ? "تجاري" : "Commercial"),

                    // ✅ نوع العقار مع مراعاة اللغة
                    PropertyTypeName = language.ToLower() == "ar" ? p.PropertyType.PropertyTypeNameAr : p.PropertyType.PropertyTypeNameEn,

                    // ✅ اسم المدينة والحي مع مراعاة اللغة
                    City = language.ToLower() == "ar" ? p.City.CityNameAr : p.City.CityNameEn,
                    District = language.ToLower() == "ar" ? p.District.DistrictNameAr : p.District.DistrictNameEn,

                    // ✅ السعر
                    Price = p.Purpose == 1
                        ? (language.ToLower() == "ar"
                            ? $"الإيجار: {(p.RentMonthlyPrice.HasValue ? $"{p.RentMonthlyPrice} ر.س" : "غير متوفر")}"
                            : $"Rent: {(p.RentMonthlyPrice.HasValue ? $"{p.RentMonthlyPrice} SAR" : "Not Available")}")
                        : (language.ToLower() == "ar"
                            ? $"السعر: {(p.SalePrice.HasValue ? $"{p.SalePrice} ر.س" : "غير متوفر")}"
                            : $"Price: {(p.SalePrice.HasValue ? $"{p.SalePrice} SAR" : "Not Available")}"),

                    // ✅ تحديد هل هو مميز
                    IsFeatured = p.IsFeatured,

                    // ✅ هل هو مفضل؟
                    IsFavorited = true,

                    // ✅ الصورة الرئيسية
                    MainImage = _dbContext.PropertyMedia
                        .Where(m => m.PropertyId == p.Id && m.IsMain && !m.IsDeleted)
                        .Select(m => m.FileName)
                        .FirstOrDefault(),

                    // ✅ عدد الغرف
                    NumberOfRooms = _dbContext.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.RoomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),

                    // ✅ عدد الحمامات
                    NumberOfBathrooms = _dbContext.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.BathroomsAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault(),

                    // ✅ مساحة العقار
                    PropertyArea = _dbContext.PropertyAttributeValues
                        .Where(a => a.PropertyId == p.Id && a.PropertyAttributeId == AppConstants.AreaAttributeId)
                        .Select(a => int.Parse(a.Value))
                        .FirstOrDefault()
                })
                .ToListAsync();

            if (!properties.Any())
            {
                return new ResponseDto<List<PropertyLiteFavoriteDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoPropertiesFound", language),
                    Data = new List<PropertyLiteFavoriteDto>()
                };
            }

            return new ResponseDto<List<PropertyLiteFavoriteDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PropertiesFetched", language),
                Data = properties
            };
        }
    }

}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Aqarat.Application.Interfaces
{
    public interface IPropertyService
    {
        Task<ResponseDto<List<PropertyLiteDto>>> GetDraftPropertiesByUserIdAsync(string userId, string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetUnderReviewPropertiesByUserIdAsync(string userId, string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetRejectedPropertiesByUserIdAsync(string userId, string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByUserIdAsync(string userId, string language);
        Task<ResponseDto<BusinessOwnerInfoDto>> GetBusinessOwnerInfoAsync(string userId, string lang);
        Task<ResponseDto<PropertyDetailsDto>> GetPropertyDetailsAsync(long propertyId, string language);
        Task<ResponseDto<object>> UploadImageByPropertyIdAsync(CreatePropertyStepFourDto dto, IFormFile? mediaFile, string language);
        Task<ResponseDto<object>> SetMainPropertyMediaByFileNameAsync(string fileName, string language);
        Task<ResponseDto<object>> CreatePropertyAttributeAsync(CreatePropertyAttributeDto dto, string language);
        Task<ResponseDto<object>> UpdatePropertyAttributeAsync(Guid attributeId, UpdatePropertyAttributeDto dto, string language);
        Task<ResponseDto<object>> DeletePropertyAttributeAsync(Guid attributeId, string language);
        Task<ResponseDto<object>> CreatePropertyFeatureAsync(CreatePropertyFeatureDto dto, string language);
        Task<ResponseDto<object>> UpdatePropertyFeatureAsync(Guid featureId, UpdatePropertyFeatureDto dto, string language);
        Task<ResponseDto<object>> DeletePropertyFeatureAsync(Guid featureId, string language);


        // ─── PropertyType ─────────────────────────────────────────

        Task<ResponseDto<object>> CreatePropertyTypeAsync(
            CreatePropertyTypeDto dto,
            string language);

        Task<ResponseDto<object>> UpdatePropertyTypeAsync(
            Guid id,
            UpdatePropertyTypeDto dto,
            string language);

        Task<ResponseDto<object>> DeletePropertyTypeAsync(
            Guid id,
            string language);


        // ─── City ───────────────────────────────────────────────────

        Task<ResponseDto<object>> CreateCityAsync(
            CreateCityDto dto,
            string language);

        Task<ResponseDto<object>> UpdateCityAsync(
            int id,
            UpdateCityDto dto,
            string language);

        Task<ResponseDto<object>> DeleteCityAsync(
            int id,
            string language);


        // ─── District ──────────────────────────────────────────────

        Task<ResponseDto<object>> CreateDistrictAsync(
            CreateDistrictDto dto,
            string language);

        Task<ResponseDto<object>> UpdateDistrictAsync(
            int id,
            UpdateDistrictDto dto,
            string language);

        Task<ResponseDto<object>> DeleteDistrictAsync(
            int id,
            string language);
        Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByAqaratUniqueIdAsync(string aqaratUniqueId, string language);

        Task<ResponseDto<string>> GetPropertyAdditionalDetailsAsync(long propertyId, string language);

        Task<ResponseDto<List<string>>> GetPropertyBoundariesAsync(long propertyId, string language);

        Task<ResponseDto<object>> DeletePropertyMediaByFileNameAsync(string fileName, string language);

        Task<ResponseDto<object>> DeletePropertyAsync(long propertyId, string language);

        Task<ResponseDto<FullPropertyDetailsDto>> EditPropertyFullAsync(FullPropertyDetailsDto dto, string language);

        Task<ResponseDto<FullPropertyDetailsDto>> GetFullPropertyDetailsForEditAsync(long propertyId, string language);

        Task<ResponseDto<BusinessOwnerDto>> GetBusinessOwnerByPropertyIdAsync(long propertyId, string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetAllFeaturedPropertiesAsync(string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetFeaturedPropertiesAsync(string language);

        // Step One: Create basic property record
        Task<ResponseDto<object>> CreatePropertyStepOneAsync(CreatePropertyStepOneDto dto, string language);

        // Step Two: Update category, type, attributes, boundaries, and commercial number
        Task<ResponseDto<object>> UpdatePropertyStepTwoAsync(CreatePropertyStepTwoDto dto, string language);

        // Step Three: Update property features
        Task<ResponseDto<object>> UpdatePropertyStepThreeAsync(CreatePropertyStepThreeDto dto, string language);

        // Step Four: Upload media items (metadata update; actual file uploads via multipart)
        Task<ResponseDto<object>> UpdatePropertyStepFourAsync(CreatePropertyStepFourDto dto, IFormFile? mediaFile, string language);

        // Step Five: Additional details and featured info
        Task<ResponseDto<object>> UpdatePropertyStepFiveAsync(CreatePropertyStepFiveDto dto, string language);

        // Step Six: Finalize property record (mark as complete)
        Task<ResponseDto<object>> FinalizePropertyAsync(CreatePropertyFinalizeDto dto, string language);

        Task<ResponseDto<List<PropertyTypeDto>>> GetPropertyTypesByCategoryAsync(Guid? propertyCategoryId, string language);

        Task<ResponseDto<List<PropertyAttributeDto>>> GetPropertyAttributesByTypeAsync(Guid propertyCategoryId, Guid propertyTypeId, string language);

        Task<ResponseDto<List<PropertyFeatureDto>>> GetPropertyFeaturesByTypeAsync(Guid propertyCategoryId, Guid propertyTypeId, string language);

        Task<ResponseDto<List<DistrictDto>>> GetDistrictsByCityAsync(int cityId, string language);

        Task<ResponseDto<List<CityDto>>> GetCitiesAsync(string language);
        Task<ResponseDto<List<CityDto>>> GetCitiesAsync(string Key, string language);

        Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesByUserAndBusinessAsync(
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
            string userId,
            string language
        );

        Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesByBrokerAsync(
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
            string userId,
            string language
        );

        Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredFeaturedPropertiesAsync(
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
            string language
        );


        Task<ResponseDto<List<PropertyLiteDto>>> MapAsync(
         int? purpose,
         Guid? categoryId,
         Guid? propertyTypeId,
         int? minRentPrice,
         int? maxRentPrice,
         int? minSalePrice,
         int? maxSalePrice,
         int? minArea,
         int? maxArea,
         int? minRooms,
         int? maxRooms,
         int? minBathrooms,
         int? maxBathrooms,
         string language
         );


        Task<ResponseDto<List<PropertyLiteDto>>> GetFilteredPropertiesAsync(
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
            string language
        );



        Task<ResponseDto<List<PropertyLiteDashboardDto>>> GetAllPendingPropertiesAsync(
        int? purpose,
        Guid? categoryId,
        Guid? propertyTypeId,
        int? minRentPrice,
        int? maxRentPrice,
        int? minSalePrice,
        int? maxSalePrice,
        int? minArea,
        int? maxArea,
        int? minRooms,
        int? maxRooms,
        int? minBathrooms,
        int? maxBathrooms,
        string language
        );


        Task<ResponseDto<List<PropertyLiteForAdminDto>>> GetAllPropertiesForAdminAsync(
            string? UserId,
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
           
            string language
        );


        Task<ResponseDto<List<PropertyLiteDto>>> GetAllPropertiesPAsync(
            string? UserId,
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
              int? CityId,
            int? DistrictId,
            string language
        );

        Task<ResponseDto<List<PropertyLiteDashboardDto>>> GetAllPropertiesAsync(
            string? UserId,
            int? purpose,
            Guid? categoryId,
            Guid? propertyTypeId,
            int? minRentPrice,
            int? maxRentPrice,
            int? minSalePrice,
            int? maxSalePrice,
            int? minArea,
            int? maxArea,
            int? minRooms,
            int? maxRooms,
            int? minBathrooms,
            int? maxBathrooms,
            string language
        );

        // استرجاع جميع الصور لعقار معين
        Task<ResponseDto<List<string>>> GetPropertyMediaAsync(long propertyId, string language);

        // استرجاع جميع الخصائص لعقار معين
        Task<ResponseDto<Dictionary<string, string>>> GetPropertyAttributesAsync(long propertyId, string language);

        // استرجاع جميع الميزات لعقار معين
        Task<ResponseDto<Dictionary<string, string>>> GetPropertyFeaturesAsync(long propertyId, string language);

    }
}
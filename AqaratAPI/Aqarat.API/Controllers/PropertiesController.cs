using Microsoft.AspNetCore.Mvc;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aqarat.Domain.Entities;
using Aqarat.Application.Utilities;

namespace Aqarat.API.Controllers
{
    [Route("api/properties")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertiesController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }



        [HttpGet("get-under-review-by-user/{userId}")]
        public async Task<IActionResult> GetUnderReviewPropertiesByUserId(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetUnderReviewPropertiesByUserIdAsync(userId, language);
            return Ok(result);
        }

        [HttpGet("get-rejected-by-user/{userId}")]
        public async Task<IActionResult> GetRejectedPropertiesByUserId(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetRejectedPropertiesByUserIdAsync(userId, language);
            return Ok(result);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetPropertiesByUserId(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertiesByUserIdAsync(userId, language);
            return Ok(result);
        }

        [HttpGet("get-draft-by-user/{userId}")]
        public async Task<IActionResult> GetDraftPropertiesByUserId(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetDraftPropertiesByUserIdAsync(userId, language);
            return Ok(result);
        }

        // GET: api/properties/business-owner-info/{userId}
        [HttpGet("business-owner-info/{userId}")]
        public async Task<IActionResult> GetBusinessOwnerInfo(string userId)
        {
            var lang = HttpContext.Request.Headers["Accept-Language"].ToString();
            if (string.IsNullOrWhiteSpace(lang))
                lang = "ar"; // اللغة الافتراضية

            var result = await _propertyService.GetBusinessOwnerInfoAsync(userId, lang);

            if (result == null || !result.IsSuccess || result.Data == null)
                return NotFound(result); // يعيد الرسالة مثل UserNotFound

            return Ok(result);
        }



        [HttpGet("{propertyId}")]
        public async Task<IActionResult> GetPropertyDetails(
            long propertyId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyDetailsAsync(propertyId, language);
            if (!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }



        [HttpPost("upload-property-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImageByPropertyId(
         [FromForm] CreatePropertyStepFourDto dto,
         IFormFile? mediaFile,
         [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UploadImageByPropertyIdAsync(dto, mediaFile, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("set-main")]
        public async Task<IActionResult> SetMain([FromBody] SetMainPropertyMediaRequestDTO req)
        {
            ResponseDto<object> resp = await _propertyService.SetMainPropertyMediaByFileNameAsync(req.FileName, req.Language);
            if (!resp.IsSuccess)
                return BadRequest(resp);
            return Ok(resp);
        }


        // ─── PropertyAttributes Endpoints ───────────────────────────────────────


        /// <summary>
        /// إنشاء خاصية جديدة
        /// POST /api/Properties/Attributes?lang={lang}
        /// </summary>
        [HttpPost("Attributes")]
        public async Task<IActionResult> CreateAttribute([FromBody] CreatePropertyAttributeDto dto, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.CreatePropertyAttributeAsync(dto, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// تحديث خاصية موجودة
        /// PUT /api/Properties/Attributes/{id}?lang={lang}
        /// </summary>
        [HttpPut("Attributes/{id:guid}")]
        public async Task<IActionResult> UpdateAttribute(Guid id, [FromBody] UpdatePropertyAttributeDto dto, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.UpdatePropertyAttributeAsync(id, dto, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// حذف خاصية (Soft‐Delete)
        /// DELETE /api/Properties/Attributes/{id}?lang={lang}
        /// </summary>
        [HttpDelete("Attributes/{id:guid}")]
        public async Task<IActionResult> DeleteAttribute(Guid id, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.DeletePropertyAttributeAsync(id, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }


        // ─── PropertyFeatures Endpoints ────────────────────────────────────────

        /// <summary>
        /// إنشاء ميزة جديدة
        /// POST /api/Properties/Features?lang={lang}
        /// </summary>
        [HttpPost("Features")]
        public async Task<IActionResult> CreateFeature([FromBody] CreatePropertyFeatureDto dto, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.CreatePropertyFeatureAsync(dto, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// تحديث ميزة موجودة
        /// PUT /api/Properties/Features/{id}?lang={lang}
        /// </summary>
        [HttpPut("Features/{id:guid}")]
        public async Task<IActionResult> UpdateFeature(Guid id, [FromBody] UpdatePropertyFeatureDto dto, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.UpdatePropertyFeatureAsync(id, dto, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// حذف ميزة (Soft‐Delete)
        /// DELETE /api/Properties/Features/{id}?lang={lang}
        /// </summary>
        [HttpDelete("Features/{id:guid}")]
        public async Task<IActionResult> DeleteFeature(Guid id, [FromQuery] string lang = "en")
        {
            var result = await _propertyService.DeletePropertyFeatureAsync(id, lang);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }


        // City
        [HttpPost("cities")]
        public async Task<IActionResult> CreateCity([FromBody] CreateCityDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.CreateCityAsync(dto, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("cities/{id:guid}")]
        public async Task<IActionResult> UpdateCity(int id, [FromBody] UpdateCityDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdateCityAsync(id, dto, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("cities/{id:guid}")]
        public async Task<IActionResult> DeleteCity(int id,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.DeleteCityAsync(id, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        // District
        [HttpPost("districts")]
        public async Task<IActionResult> CreateDistrict([FromBody] CreateDistrictDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.CreateDistrictAsync(dto, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("districts/{id:guid}")]
        public async Task<IActionResult> UpdateDistrict(int id, [FromBody] UpdateDistrictDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdateDistrictAsync(id, dto, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("districts/{id:guid}")]
        public async Task<IActionResult> DeleteDistrict(int id,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.DeleteDistrictAsync(id, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        // PropertyType
        [HttpPost("property-types")]
        public async Task<IActionResult> CreatePropertyType([FromBody] CreatePropertyTypeDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.CreatePropertyTypeAsync(dto, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("property-types/{id:guid}")]
        public async Task<IActionResult> UpdatePropertyType(Guid id, [FromBody] UpdatePropertyTypeDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdatePropertyTypeAsync(id, dto, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("property-types/{id:guid}")]
        public async Task<IActionResult> DeletePropertyType(Guid id,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.DeletePropertyTypeAsync(id, language);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }


        /// <summary>
        ///   احصل على جميع عقارات المستخدم بناءً على AqaratUniqueId
        /// </summary>
        [HttpGet("by-aqarat-unique-id/{aqaratUniqueId}")]
        public async Task<IActionResult> GetPropertiesByAqaratUniqueId(
            string aqaratUniqueId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertiesByAqaratUniqueIdAsync(aqaratUniqueId, language);
            if (!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }



        [HttpGet("{propertyId}/additional-details")]
        public async Task<IActionResult> GetPropertyAdditionalDetails(
        long propertyId,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyAdditionalDetailsAsync(propertyId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("{propertyId}/boundaries")]
        public async Task<IActionResult> GetPropertyBoundaries(
        long propertyId,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyBoundariesAsync(propertyId, language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }



        [HttpDelete("delete-media/{fileName}")]
        public async Task<IActionResult> DeletePropertyMedia(string fileName, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.DeletePropertyMediaByFileNameAsync(fileName, language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }



        [HttpDelete("delete/{propertyId}")]
        public async Task<IActionResult> DeleteProperty(long propertyId, [FromQuery] string language = "ar")
        {
            var result = await _propertyService.DeletePropertyAsync(propertyId, language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPut("edit-property")]
        public async Task<IActionResult> EditProperty([FromBody] FullPropertyDetailsDto dto,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.EditPropertyFullAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }



        [HttpGet("{propertyId}/full-details-for-edit")]
        public async Task<IActionResult> GetFullPropertyDetailsForEdit(long propertyId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetFullPropertyDetailsForEditAsync(propertyId, language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("{propertyId}/business-owner")]
        public async Task<IActionResult> GetBusinessOwnerByPropertyId(
        long propertyId,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetBusinessOwnerByPropertyIdAsync(propertyId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("get-filtered-property-by-broker")]
        public async Task<IActionResult> GetFilteredPropertiesByBroker(
           [FromQuery] int? purpose,
           [FromQuery] Guid? categoryId,
           [FromQuery] Guid? propertyTypeId,
           [FromQuery] int? minRentPrice,
           [FromQuery] int? maxRentPrice,
           [FromQuery] int? minSalePrice,
           [FromQuery] int? maxSalePrice,
           [FromQuery] int? minArea,
           [FromQuery] int? maxArea,
           [FromQuery] int? minRooms,
           [FromQuery] int? maxRooms,
           [FromQuery] int? minBathrooms,
           [FromQuery] int? maxBathrooms,
           [FromQuery] string userId,
           [FromHeader(Name = "Accept-Language")] string language = "en"
       )
        {
            var result = await _propertyService.GetFilteredPropertiesByUserAndBusinessAsync(
                purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms,
                userId, language
            );
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("get-featured-filtered-property-homepage")]
        public async Task<IActionResult> GetFilteredFeaturedProperties(
            [FromQuery] int? purpose,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? propertyTypeId,
            [FromQuery] int? minRentPrice,
            [FromQuery] int? maxRentPrice,
            [FromQuery] int? minSalePrice,
            [FromQuery] int? maxSalePrice,
            [FromQuery] int? minArea,
            [FromQuery] int? maxArea,
            [FromQuery] int? minRooms,
            [FromQuery] int? maxRooms,
            [FromQuery] int? minBathrooms,
            [FromQuery] int? maxBathrooms,
            [FromHeader(Name = "Accept-Language")] string language = "en"
        )
        {
            var result = await _propertyService.GetFilteredFeaturedPropertiesAsync(
                purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms,
                language
            );
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("get-all-featured-property-homepage")]
        public async Task<IActionResult> GetAllFeaturedProperties(
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetAllFeaturedPropertiesAsync(language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("get-featured-property-homepage")]
        public async Task<IActionResult> GetFeaturedProperties(
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetFeaturedPropertiesAsync(language);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        // Step One: Create draft property with basic info and location.
        [HttpPost("addpropertystep1")]
        public async Task<IActionResult> CreatePropertyStepOne(
        [FromBody] CreatePropertyStepOneDto dto,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.CreatePropertyStepOneAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        // Step Two: Update category, type, dynamic attributes, boundaries, and (optionally) process a commercial file.
        [HttpPost("addpropertystep2")]
        public async Task<IActionResult> UpdatePropertyStepTwo([FromBody] CreatePropertyStepTwoDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdatePropertyStepTwoAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        // Step Three: Update property features.
        [HttpPost("addpropertystep3")]
        public async Task<IActionResult> UpdatePropertyStepThree([FromBody] CreatePropertyStepThreeDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdatePropertyStepThreeAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        // Step Four: Upload property media.
        [HttpPost("addpropertystep4")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdatePropertyStepFour(
         [FromForm] CreatePropertyStepFourDto dto,
         IFormFile? mediaFile,
         [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdatePropertyStepFourAsync(dto, mediaFile, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        // Step Five: Update additional details and featured info.
        [HttpPost("addpropertystep5")]
        public async Task<IActionResult> UpdatePropertyStepFive([FromBody] CreatePropertyStepFiveDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.UpdatePropertyStepFiveAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        // Step Six: Finalize the property (mark as complete).
        [HttpPost("addpropertyfinalize")]
        public async Task<IActionResult> FinalizeProperty([FromBody] CreatePropertyFinalizeDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.FinalizePropertyAsync(dto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("property-types/by-category/{propertyCategoryId?}")]
        public async Task<IActionResult> GetPropertyTypesByCategory(
            Guid? propertyCategoryId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyTypesByCategoryAsync(propertyCategoryId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("property-attributes/by-type")]
        public async Task<IActionResult> GetPropertyAttributesByType(
             [FromQuery] Guid propertyCategoryId,
             [FromQuery] Guid propertyTypeId,
             [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyAttributesByTypeAsync(propertyCategoryId, propertyTypeId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpGet("property-features/by-type")]
        public async Task<IActionResult> GetPropertyFeaturesByType(
             [FromQuery] Guid propertyCategoryId,
             [FromQuery] Guid propertyTypeId,
             [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyFeaturesByTypeAsync(propertyCategoryId, propertyTypeId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("get-cities")]
        public async Task<IActionResult> GetCities(
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetCitiesAsync(language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("get-cities/Search")]
        public async Task<IActionResult> GetCities([FromQuery] string Key,
           [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetCitiesAsync(Key,language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("districts/by-city")]
        public async Task<IActionResult> GetDistrictsByCity(
            [FromQuery] int cityId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetDistrictsByCityAsync(cityId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        /// <summary>
        ///  GetAllPropertiesP -> P for (Public) Use
        /// </summary>
        [HttpGet("GetAllPropertiesForAdmin")]
        public async Task<IActionResult> GetAllPropertiesForAdmin(
            [FromQuery] string? UserId,
            [FromQuery] int? purpose,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? propertyTypeId,
            [FromQuery] int? minRentPrice,
            [FromQuery] int? maxRentPrice,
            [FromQuery] int? minSalePrice,
            [FromQuery] int? maxSalePrice,
            [FromQuery] int? minArea,
            [FromQuery] int? maxArea,
            [FromQuery] int? minRooms,
            [FromQuery] int? maxRooms,
            [FromQuery] int? minBathrooms,
            [FromQuery] int? maxBathrooms,
            
            [FromHeader(Name = "Accept-Language")] string language = "ar"
        )
        {
            var properties = await _propertyService.GetAllPropertiesForAdminAsync(
                UserId, purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms,
                language
            );

            return Ok(properties);
        }

        /// <summary>
        ///  GetAllPropertiesP -> P for (Public) Use
        /// </summary>
        [HttpGet("GetAllPropertiesP")]
        public async Task<IActionResult> GetAllPropertiesP(
            [FromQuery] string? UserId,
            [FromQuery] int? purpose,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? propertyTypeId,
            [FromQuery] int? minRentPrice,
            [FromQuery] int? maxRentPrice,
            [FromQuery] int? minSalePrice,
            [FromQuery] int? maxSalePrice,
            [FromQuery] int? minArea,
            [FromQuery] int? maxArea,
            [FromQuery] int? minRooms,
            [FromQuery] int? maxRooms,
            [FromQuery] int? minBathrooms,
            [FromQuery] int? maxBathrooms,
             [FromQuery] int? CityId,
            [FromQuery] int? DistrictId,
            [FromHeader(Name = "Accept-Language")] string language = "ar"
        )
        {
            var properties = await _propertyService.GetAllPropertiesPAsync(
                UserId, purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms, CityId, DistrictId,
                language
            );

            return Ok(properties);
        }

        /// <summary>
        ///  استرجاع قائمة العقارات بناءً على الفلاتر المحددة
        /// </summary>
        [HttpGet("GetAllProperties")]
        public async Task<IActionResult> GetAllProperties(
            [FromQuery] string? UserId,
            [FromQuery] int? purpose,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? propertyTypeId,
            [FromQuery] int? minRentPrice,
            [FromQuery] int? maxRentPrice,
            [FromQuery] int? minSalePrice,
            [FromQuery] int? maxSalePrice,
            [FromQuery] int? minArea,
            [FromQuery] int? maxArea,
            [FromQuery] int? minRooms,
            [FromQuery] int? maxRooms,
            [FromQuery] int? minBathrooms,
            [FromQuery] int? maxBathrooms,
            [FromHeader(Name = "Accept-Language")] string language = "ar"
        )
        {
            var properties = await _propertyService.GetAllPropertiesAsync(
                UserId, purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms,
                language
            );

            return Ok(properties);
        }

        [HttpGet("GetAllPendingProperties")]
        public async Task<IActionResult> GetAllPendingProperties(
            [FromQuery] int? purpose,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? propertyTypeId,
            [FromQuery] int? minRentPrice,
            [FromQuery] int? maxRentPrice,
            [FromQuery] int? minSalePrice,
            [FromQuery] int? maxSalePrice,
            [FromQuery] int? minArea,
            [FromQuery] int? maxArea,
            [FromQuery] int? minRooms,
            [FromQuery] int? maxRooms,
            [FromQuery] int? minBathrooms,
            [FromQuery] int? maxBathrooms,
            [FromHeader(Name = "Accept-Language")] string language = "ar"
        )
        {
            var properties = await _propertyService.GetAllPendingPropertiesAsync(
                purpose, categoryId, propertyTypeId,
                minRentPrice, maxRentPrice,
                minSalePrice, maxSalePrice,
                minArea, maxArea,
                minRooms, maxRooms,
                minBathrooms, maxBathrooms,
                language
            );

            return Ok(properties);
        }

        /// <summary>
        ///  استرجاع قائمة العقارات بناءً على الفلاتر المحددة
        /// </summary>
        [HttpGet("map")]
        public async Task<IActionResult> Map(
            [FromQuery] PropertySearch Data,
            [FromHeader(Name = "Accept-Language")] string language = "en"
        )
        {
            var properties = await _propertyService.MapAsync(
                Data.purpose, Data.categoryId, Data.propertyTypeId,
                 Data.minRentPrice, Data.maxRentPrice,
                Data.minSalePrice, Data.maxSalePrice,
                 Data.minArea, Data.maxArea,
                Data.minRooms, Data.maxRooms,
                Data.minBathrooms, Data.maxBathrooms,
                language
            );

            return Ok(properties);
        }
        [HttpGet("{propertyId}/media")]
        public async Task<IActionResult> GetPropertyMedia(
            long propertyId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _propertyService.GetPropertyMediaAsync(propertyId, language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("{propertyId}/attributes")]
        public async Task<IActionResult> GetPropertyAttributes(long propertyId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var attributes = await _propertyService.GetPropertyAttributesAsync(propertyId, language);
            return Ok(attributes);
        }

        [HttpGet("{propertyId}/features")]
        public async Task<IActionResult> GetPropertyFeatures(long propertyId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var features = await _propertyService.GetPropertyFeaturesAsync(propertyId, language);
            return Ok(features);
        }
    }
}
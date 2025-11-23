using Aqarat.Application.DTOs;
using Aqarat.Application.DTOs.WebDashboard;
using Aqarat.Application.Interfaces;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.Implementations;
using Aqarat.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using static Aqarat.Infrastructure.Services.WebDashboardService;


namespace Aqarat.API.Controllers
{
    //[Authorize(Roles = "Superadmin,Admin")]
    [Route("api/web-dashboard")]
    [ApiController]
    public class WebDashboardController : ControllerBase
    {
        private readonly IWebDashboardService _dashboardService;
        private readonly ApplicationDbContext _context;

        public WebDashboardController(IWebDashboardService dashboardService, ApplicationDbContext applicationDbContext)
        {
            _dashboardService = dashboardService;
            _context = applicationDbContext;
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus(
            [FromBody] UpdateStatusDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            bool isArabic = language.Equals("ar", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(dto.RequiredType))
                return BadRequest(new
                {
                    IsSuccess = false,
                    Message = isArabic ? "نوع الكيان (RequiredType) مطلوب." : "RequiredType is required."
                });

            object entity = null;

            switch (dto.RequiredType.ToLower())
            {
                case "property":
                    entity = await _context.Properties.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDeleted);
                    break;

                case "ad":
                    entity = await _context.Advertisements.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDeleted);
                    break;

                case "propertyrequest":
                    entity = await _context.PropertyRequests.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDeleted);
                    break;

                default:
                    return BadRequest(new
                    {
                        IsSuccess = false,
                        Message = isArabic ? "نوع الكيان غير صالح." : "Invalid RequiredType."
                    });
            }

            if (entity == null)
                return NotFound(new
                {
                    IsSuccess = false,
                    Message = isArabic ? "لم يتم العثور على الكيان." : "Entity not found."
                });

            var statusProperty = entity.GetType().GetProperty("Status");
            if (statusProperty == null)
            {
                return BadRequest(new
                {
                    IsSuccess = false,
                    Message = isArabic ? "الكيان لا يحتوي على خاصية الحالة." : "Entity does not have a Status property."
                });
            }

            statusProperty.SetValue(entity, dto.NewStatus);

            var updatedAtProp = entity.GetType().GetProperty("UpdatedAt");
            if (updatedAtProp != null)
                updatedAtProp.SetValue(entity, DateTime.UtcNow);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                IsSuccess = true,
                Message = isArabic ? "تم تحديث الحالة بنجاح." : "Status updated successfully."
            });
        }




        #region 🏢 Offices
        #endregion

        #region 👤 Owners
        #endregion

        #region 👥 Users

        [HttpPut("update-user")]
        public async Task<IActionResult> UpdateUser([FromBody] AdminUpdateUserRequestDto dto, string lang = "ar")
        {
            var result = await _dashboardService.UpdateUserForAdminAsync(dto, lang);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        /*
        [HttpGet("get-all-users-details-for-admin")]
        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "SuperAdmin")]
        public async Task<IActionResult> GetAllUsersDetailsForAdmin(
         [FromHeader(Name = "Accept-Language")] string language = "en",
         [FromHeader(Name = "Required-Type")] string? requiredType = null)
        {
            var result = await _dashboardService.GetAllUsersDetailsForAdminAsync(language, requiredType);
            if (!result.IsSuccess) return NotFound(result);

            return Ok(result);
        }
        */

        [HttpGet("get-all-users-details-for-admin")]
        public async Task<IActionResult> GetAllUsersDetailsForAdmin(
         [FromHeader(Name = "Accept-Language")] string language = "en",
         [FromHeader(Name = "Required-Type")] string? requiredType = null)
        {
            var result = await _dashboardService.GetAllUsersDetailsForAdminAsync(language, requiredType);

            if (!result.IsSuccess)
                return Ok(new { data = new List<object>() }); // لا ترجع NotFound

            return Ok(new { data = result.Data });
        }



        [HttpGet("get-user-details-for-admin/{userId}")]
        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "SuperAdmin")]
        public async Task<IActionResult> GetUserDetailsForAdmin(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _dashboardService.GetUserDetailsForAdminAsync(userId, language);
            if (!result.IsSuccess) return NotFound(result);

            return Ok(result);
        }


        #endregion

        #region 🏠 Properties

        [HttpPost("update-property-status-only")]
        public async Task<IActionResult> UpdatePropertyStatusOnly([FromBody] UpdatePropertyStatusOnlyDto dto)
        {
            var result = await _dashboardService.UpdatePropertyStatusOnlyAsync(dto.Id, dto.Status);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }


        [HttpPost("update-property-status")]
        public async Task<IActionResult> UpdatePropertyStatus([FromBody] UpdatePropertyStatusDto dto)
        {
            var result = await _dashboardService.UpdatePropertyStatusAsync(dto.Id, dto.Field, dto.Value);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }


        #endregion

        #region 📝 Property Requests


        [HttpPost("update-property-request-status")]
        public async Task<IActionResult> UpdatePropertyRequestStatus([FromBody] UpdatePropertyRequestStatusDto dto)
        {
            var request = await _context.PropertyRequests
                .FirstOrDefaultAsync(r => r.Id == dto.Id && !r.IsDeleted);

            if (request == null)
                return NotFound(new
                {
                    IsSuccess = false,
                    Message = "لم يتم ايجاد السجل المطلوب"
                });

            request.Status = dto.NewStatus;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                IsSuccess = true,
                Message = "تم التحديث بنجاح"
            });
        }


        [HttpGet("get-all-property-requests-simple")]
        public async Task<IActionResult> GetAllPropertyRequestsSimple(
            [FromHeader(Name = "Accept-Language")] string language = "en",
            [FromHeader(Name = "Required-Type")] string? requiredType = null)
        {
            var result = await _dashboardService.GetAllPropertyRequestsSimpleAsync(language, requiredType);

            if (result == null || result.Count == 0)
            {
                return NotFound(new
                {
                    IsSuccess = false,
                    Message = language == "ar" ? "لم يتم العثور على طلبات" : "No property requests found",
                    Data = new List<PropertyRequestSimpleDto>()
                });
            }

            return Ok(new { IsSuccess = true, Data = result });
        }



        #endregion

        #region 📢 Advertisements
        #endregion

        #region 💳 Payments
        #endregion

        #region 🔐 Roles & Admins
        #endregion

        #region ⚙️ Settings

        [HttpPost("unmap-attribute")]
        public async Task<IActionResult> UnmapAttribute([FromBody] IdOnlyDto dto)
        {
            var result = await _dashboardService.UnmapAttributeAsync(dto.Id);
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("unmap-feature")]
        public async Task<IActionResult> UnmapFeature([FromBody] IdOnlyDto dto)
        {
            var result = await _dashboardService.UnmapFeatureAsync(dto.Id);
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }



        [HttpPost("map-attribute")]
        public async Task<IActionResult> MapAttributeToType([FromBody] MapAttributeToTypeDto dto)
        {
            var result = await _dashboardService.MapAttributeToTypeAsync(dto);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("map-feature")]
        public async Task<IActionResult> MapFeatureToType([FromBody] MapFeatureToTypeDto dto)
        {
            var result = await _dashboardService.MapFeatureToTypeAsync(dto);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("property-Categories")]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _dashboardService.GetCategories();
            return Ok(result);
        }


        [HttpGet("property-types-with-mappings")]
        public async Task<IActionResult> GetPropertyTypesWithMappings()
        {
            var result = await _dashboardService.GetCategoriesWithTypesAndMappingsAsync();
            return Ok(result);
        }

        [HttpGet("attributes")]
        public async Task<IActionResult> GetAllAttributes()
        {
            var result = await _dashboardService.GetAllPropertyAttributesAsync("ar");
            return Ok(result);
        }

        [HttpGet("features")]
        public async Task<IActionResult> GetAllFeatures()
        {
            var result = await _dashboardService.GetAllPropertyFeaturesAsync("ar");
            return Ok(result);
        }


        #endregion




    }

}
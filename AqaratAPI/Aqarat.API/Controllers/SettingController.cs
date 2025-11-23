using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Aqarat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingController : ControllerBase
    {
        private readonly ISettingService _settingService;

        public SettingController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet("health-check")]
        [AllowAnonymous]
        public IActionResult HealthCheck()
        {
            // تقدر تغيّر القيمة يدويًا حسب وضع النظام
            var systemStatus = "Operational";
            // أو "Maintenance" أو "Degraded" أو "Outage"

            return Ok(new
            {
                status = systemStatus,
                service = "Aqarat API",
                timestamp = DateTime.UtcNow
            });
        }


        [HttpGet("maintenance-status")]
        public async Task<IActionResult> GetMaintenanceStatus()
        {
            var isUnderMaintenance = await _settingService.IsUnderMaintenanceAsync();
            return Ok(new { IsUnderMaintenance = isUnderMaintenance });
        }
    }
}
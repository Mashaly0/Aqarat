using Aqarat.Application.Interfaces;
using Aqarat.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Aqarat.Infrastructure.Implementations
{
    public class SettingService : ISettingService
    {
        private readonly ApplicationDbContext _context;

        public SettingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetSettingValueAsIntAsync(string key)
        {
            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key);
            if (setting == null)
            {
                throw new Exception($"Setting '{key}' not found.");
            }

            if (!int.TryParse(setting.Value, out var result))
            {
                throw new Exception($"Setting '{key}' is not a valid integer.");
            }

            return result;
        }

        public async Task<bool> IsUnderMaintenanceAsync()
        {
            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == "IsUnderMaintenance");
            if (setting == null)
            {
                return false; // إذا لم يوجد، نعتبر البرنامج ليس في صيانة
            }

            return bool.TryParse(setting.Value, out var isUnderMaintenance) && isUnderMaintenance;
        }


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface ISettingService
    {
        Task<int> GetSettingValueAsIntAsync(string key); // ميثود جديدة لإرجاع `int`
        Task<bool> IsUnderMaintenanceAsync();

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class UpdateStatusDto
    {
        public string RequiredType { get; set; }  // مثلا: Property / Ad / PropertyRequest
        public long Id { get; set; }
        public byte NewStatus { get; set; }
    }

}

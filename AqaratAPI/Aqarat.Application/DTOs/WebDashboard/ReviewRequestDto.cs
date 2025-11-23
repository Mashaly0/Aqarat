using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class ReviewRequestDto
    {
        public string? Reason { get; set; }
        public string? IdempotencyKey { get; set; } // (اختياري) لمنع تكرار نفس القرار
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class BlockUserDto
    {
        public string PhoneNumber { get; set; } = default!;
        public string? Reason { get; set; }  // السبب اختياري (للسجلات إذا تدعمه بالسيرفس)
    }

    public class UnblockUserDto
    {
        public string PhoneNumber { get; set; } = default!;
    }

}

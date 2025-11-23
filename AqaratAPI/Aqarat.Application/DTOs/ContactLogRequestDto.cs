using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class ContactLogRequestDto
    {
        public string UserId { get; set; }
        public long? PropertyId { get; set; }             //  لازم تكون nullable
        public long? PropertyRequestId { get; set; }       //  لازم تكون nullable
        public byte ContactMethod { get; set; } // 1 = Whatsapp, 2 = Phone
        public byte ContactPlatform { get; set; }  // 1 = Mobile, 2 = Web
    }
}

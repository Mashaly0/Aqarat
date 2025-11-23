using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class RegisterStepTwoDto
    {
        public string PhoneNumber { get; set; }
        public string? UserTypeName { get; set; }
        public string? BusinessName { get; set; }
        public string? CommercialRegistrationNumber { get; set; }
        public string? ContactPhoneNumber { get; set; } // رقم الهاتف للتواصل
        public string? WhatsAppNumber { get; set; } // رقم الواتساب
        public int? CityId { get; set; } // 🚀 الأفضل إرسال ID بدلاً من الاسم
        public int? DistrictId { get; set; } // 🚀 الأفضل إرسال ID بدلاً من الاسم
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Email { get; set; }

    }

}

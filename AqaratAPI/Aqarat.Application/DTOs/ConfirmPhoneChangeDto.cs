using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class ConfirmPhoneChangeDto
    {
        public string NewPhoneNumber { get; set; }
        public string OtpCode { get; set; }
    }

}

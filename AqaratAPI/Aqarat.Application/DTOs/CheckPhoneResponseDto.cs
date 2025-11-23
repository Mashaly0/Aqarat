using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CheckPhoneResponseDto
    {
        public bool IsRegistrationStepOneCompleted { get; set; }
        public bool IsPhoneVerified { get; set; }
        public bool IsRegistrationStepTwoCompleted { get; set; }
        public string Message { get; set; }
        public string MessageCode { get; set; }

    }

}

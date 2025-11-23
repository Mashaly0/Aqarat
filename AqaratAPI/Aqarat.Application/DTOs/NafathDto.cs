using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class NafathRequestDto
    {
        public string nationalId { get; set; }
        public string service { get; set; } = "DigitalServiceEnrollmentWithoutBio";
        public string? phonenumebr { get; set; }
    }

    public class NafathRequestStatusDto
    {
        public string nationalId { get; set; }
        public string transId { get; set; }
        public string random { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class UpdatePropertyStatusDto
    {
        public long Id { get; set; }
        public string Field { get; set; } // isActive / isDeleted
        [JsonPropertyName("value")]
        public bool Value { get; set; }
    }

}

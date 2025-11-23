using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class PropertyRequestDetailsDto
    {
        public string Title { get; set; }
        public string? Price { get; set; }
        public string? PaymentType { get; set; }
        public string? Area { get; set; }
        public string City { get; set; }
        public List<string> Districts { get; set; }
        public string? AdditionalDetails { get; set; }
    }

}

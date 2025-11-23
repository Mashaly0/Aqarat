using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class FAL_LicenseDto
    {
        public Guid LicenseId { get; set; }
        public string LicenseName { get; set; }
        public int? SortOrder { get; set; }
    }
}

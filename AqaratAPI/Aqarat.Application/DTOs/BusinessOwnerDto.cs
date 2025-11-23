using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class BusinessOwnerDto
    {
        public string Id { get; set; } // ApplicationUser.Id
        public string? BusinessName { get; set; }
        public string? BusinessLogo { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class UpdateProfileDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; } // optional
        public string? CurrentPassword { get; set; } // مطلوب إذا أراد تغيير الباسورد
        public string? NewPassword { get; set; }      // مطلوب إذا أراد تغيير الباسورد
    }

}

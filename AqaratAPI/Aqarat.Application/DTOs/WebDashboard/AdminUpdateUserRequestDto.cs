using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class AdminUpdateUserRequestDto
    {
        public AdminUpdateUserDto User { get; set; }
        public List<UserCertificateDto> Certificates { get; set; }
    }

}

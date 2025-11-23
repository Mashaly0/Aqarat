using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class AssignRoleDto
    {
        public string UserIdentifier { get; set; }
        public Guid? UserTypeId { get; set; }
    }

}

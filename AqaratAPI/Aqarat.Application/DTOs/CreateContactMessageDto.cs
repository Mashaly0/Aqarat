using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CreateContactMessageDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactPhoneNumber { get; set; }
        public byte MessageType { get; set; } // 1, 2, or 3
        public string MessageBody { get; set; }
        public string? UserId { get; set; }
    }

}

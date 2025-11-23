using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class ContactMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactPhoneNumber { get; set; }
        public byte MessageType { get; set; } // 1=Complain, 2=Inquiry, 3=Others
        public string MessageBody { get; set; }

        public string? UserId { get; set; } // اختياري
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class ContactLog
    {
        public long Id { get; set; }
        public string UserId { get; set; } // المستخدم الذي تواصل
        public long? PropertyId { get; set; }             // ✅ nullable
        public long? PropertyRequestId { get; set; }      // ✅ nullable
        public string BusinessOwnerId { get; set; } // صاحب العقار
        public byte ContactMethod { get; set; } // 1 = Whatsapp, 2 = Phone
        public byte ContactPlatform { get; set; } // 1 = Mobile, 2 = Web
        public byte SourceType { get; set; } // 1 = Property, 2 = PropertyRequest
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; }
        public ApplicationUser BusinessOwner { get; set; }
        public Property Property { get; set; }
        public PropertyRequest PropertyRequest { get; set; } // 

    }

}

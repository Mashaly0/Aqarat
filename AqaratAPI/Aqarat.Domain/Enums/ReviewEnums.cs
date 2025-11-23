using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Enums
{
    public enum ReviewResourceType
    {
        User = 1,
        Property = 2,
        PropertyRequest = 3,
        Advertisement = 4,
        
    }

    public enum ReviewDecision
    {
        Submitted = 0,
        Approved = 1,
        Rejected = 2
    }

    public enum ModerationStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
}


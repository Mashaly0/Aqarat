using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class AdvertisementStatusDto
    {
        public long Id { get; set; }
        public byte Position { get; set; } // 1 = Top, 2 = Bottom
        public string PositionName { get; set; } // "Top" or "Bottom" (localized if needed)
        public string? ImageFileName { get; set; }
        public string? ClickUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string RemainingTime { get; set; } // "3 days", "Expired", etc.
    }

}

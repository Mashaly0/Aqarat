using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    // DTO مبسّط للتحديث من الفورم
    public class AdvertisementUpdateDto
    {
        public long Id { get; set; }
        public byte Position { get; set; }
        public string? ClickUrl { get; set; }
        public int DurationInDays { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public bool IsDeleted { get; set; }
    }
}

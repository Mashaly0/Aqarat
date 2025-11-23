using System;

namespace Aqarat.Application.DTOs
{
    public class AdvertisementDto
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public byte Position { get; set; } // 1 = Top , 2 = Bottom

        public string ImageFileName { get; set; } // ✅ Store only the filename
        public string? ClickUrl { get; set; }

        public int DurationInDays { get; set; } // ✅ Duration in days
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public bool IsDeleted { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime CreatedAt { get; set; } // ✅ Add this to fix the issue
    }
}
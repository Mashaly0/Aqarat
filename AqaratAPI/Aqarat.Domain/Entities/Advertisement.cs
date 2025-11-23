using Aqarat.Domain.Enums;
using System;

namespace Aqarat.Domain.Entities
{
    public class Advertisement
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public byte Position { get; set; } // Top = 1, Bottom = 2

        public string? ImageFileName { get; set; }
        public string? ClickUrl { get; set; }

        public int DurationInDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = false;
        public bool IsVerified { get; set; } = false;
        public bool IsDeleted { get; set; } = false;

        public ModerationStatus ReviewStatus { get; set; } = ModerationStatus.Pending;
        public string? LastReviewReason { get; set; }
        public DateTime? LastReviewedAt { get; set; }
        public string? LastReviewedByUserId { get; set; }

    }

}
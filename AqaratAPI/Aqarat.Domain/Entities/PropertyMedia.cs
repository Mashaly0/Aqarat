using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyMedia
    {
        public Guid Id { get; set; }
        public long PropertyId { get; set; }
        public Property Property { get; set; }

        public byte? FileType { get; set; } // 1 = img, 2 = video
        public string? FileName { get; set; }

        public bool IsMain { get; set; } = false;
        public int? SortOrder { get; set; } = 0;
        // If you want to preserve semantics, treat UploadedAt as CreatedAt:
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        // Soft-delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}

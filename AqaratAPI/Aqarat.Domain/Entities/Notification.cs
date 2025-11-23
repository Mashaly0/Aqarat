using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aqarat.Domain.Entities
{
    public class Notification
    {
        [Key]
        public Guid NotificationId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [Required, MaxLength(1000)]
        public string Message { get; set; }

        [Required]
        public string UserId { get; set; }  // FK to ApplicationUser

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

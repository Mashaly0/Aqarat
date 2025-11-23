using System.ComponentModel.DataAnnotations;

namespace Aqarat.Domain.Entities
{
    public class UserType
    {
        [Key]
        public Guid UserTypeId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string TypeName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ApplicationUser> Users { get; set; }
    }
}
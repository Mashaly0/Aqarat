using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Aqarat.Domain.Entities
{
    public class StaticContent
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Key { get; set; }  // مثال: Terms, ReturnPolicy, About

        [Required]
        public string ContentAr { get; set; } // النص بالعربية

        [Required]
        public string ContentEn { get; set; } // النص بالإنجليزية

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}


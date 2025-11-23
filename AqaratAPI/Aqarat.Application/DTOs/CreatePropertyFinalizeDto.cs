using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CreatePropertyFinalizeDto
    {
        [Required(ErrorMessage = "Property ID is required.")]
        public long PropertyId { get; set; }

        /// <summary>
        /// When finalizing, this flag is set to false (i.e., not a draft) to mark the property as complete.
        /// </summary>
        /// [Required(ErrorMessage = "Draft flag is required.")]
    }
}

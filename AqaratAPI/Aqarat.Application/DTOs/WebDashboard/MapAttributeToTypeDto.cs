using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class MapAttributeToTypeDto
    {
        public Guid PropertyTypeId { get; set; }
        public Guid PropertyCategoryId { get; set; }
        public Guid PropertyAttributeId { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class AddPropertyTypeDto
    {
        public Guid PropertyCategoryId { get; set; }
        public string PropertyTypeNameAr { get; set; }
        public string PropertyTypeNameEn { get; set; }
        public int SortOrder { get; set; }
    }

}

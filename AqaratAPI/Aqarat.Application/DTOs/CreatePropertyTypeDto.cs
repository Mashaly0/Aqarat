using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CreatePropertyTypeDto
    {
        public Guid CategoryId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int SortOrder { get; set; }

    }

}

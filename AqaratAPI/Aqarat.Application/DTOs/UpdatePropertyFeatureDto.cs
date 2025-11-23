using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class UpdatePropertyFeatureDto
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public byte PropertyFeatureType { get; set; }
        public string UnitEn { get; set; }
        public string UnitAr { get; set; }
        public string OptionsEn { get; set; }
        public string OptionsAr { get; set; }
        public string DescriptionsEn { get; set; }
        public string DescriptionsAr { get; set; }
        public int SortOrder { get; set; }
    }
}

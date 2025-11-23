using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs.WebDashboard
{
    public class SettingsGeneralDTOs
    {


        public class CategoryWithTypesDto
        {
            public Guid CategoryId { get; set; }
            public string CategoryNameAr { get; set; }
            public string CategoryNameEn { get; set; }

            public List<PropertyTypeDashboardDto> Types { get; set; } = new();
        }

        public class PropertyTypeDashboardDto
        {
            public Guid TypeId { get; set; }
            public string TypeNameAr { get; set; }
            public string TypeNameEn { get; set; }
            public Guid CategoryId { get; set; }
            public int? SortOrder { get; set; }

            public List<DashboardPropertyAttributeDto> Attributes { get; set; } = new();
            public List<DashboardPropertyFeatureDto> Features { get; set; } = new();
        }

        public class DashboardPropertyAttributeDto
        {
            public Guid Id { get; set; }
            public int MappingId { get; set; }
            public string NameAr { get; set; }
            public string NameEn { get; set; }
            public byte Type { get; set; }
            public string UnitAr { get; set; }
            public string UnitEn { get; set; }
        }

        public class DashboardPropertyFeatureDto
        {
            public Guid Id { get; set; }
            public int MappingId { get; set; }
            public string NameAr { get; set; }
            public string NameEn { get; set; }
            public byte Type { get; set; }
            public string UnitAr { get; set; }
            public string UnitEn { get; set; }
        }



    }


}

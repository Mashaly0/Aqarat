using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class PropertyRequestDistrict
    {
        public long Id { get; set; } // معرف فريد للحي المرتبط بالطلب

        public long RequestId { get; set; } // معرف الطلب المرتبط
        [JsonIgnore] // هذا يمنع الحلقة الدائرية عند تحويل الكائن إلى JSON
        public PropertyRequest Request { get; set; }

        public int DistrictId { get; set; } // معرف الحي
        public District District { get; set; }
    }
}

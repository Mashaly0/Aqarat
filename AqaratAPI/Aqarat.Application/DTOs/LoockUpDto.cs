using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class LoockUpDto<T> where T : struct
    {
        public T Id { get; set; }
        public string Name { get; set; }
        public int SortOrder { get; set; }
    }
}

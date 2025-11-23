using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    public class CreateResponseDto
    {
        public long RequestId { get; set; }
        public string AgentId { get; set; }
        public decimal? ProposedPrice { get; set; }
        public string Message { get; set; }
    }

}

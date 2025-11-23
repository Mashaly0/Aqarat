using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class WebhookLog
    {
        public Guid Id { get; set; }

        public string Provider { get; set; } = "Moyasar";
        public string EventType { get; set; } = default!;
        public string? RemoteEventId { get; set; } // Optional from Moyasar
        public string? WebhookId { get; set; }     // Optional from Moyasar

        public string Status { get; set; } = "Received"; // Received / Error / Ignored / Processed

        public string RawPayload { get; set; } = default!; // Original body
        public string? ResponseMessage { get; set; }

        public int ResponseCode { get; set; }
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; } // وقت إنهاء المعالجة
        public int? ProcessingTimeMs { get; set; } // الوقت بالميلي ثانية

    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public class WebhookRegistration
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = default!;
        public string SecretToken { get; set; } = default!;
        public string Events { get; set; } = default!; // payment_paid,payment_failed,...
        public string Provider { get; set; } = "Moyasar";
        public string? RemoteWebhookId { get; set; } // ID returned by Moyasar after creation
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

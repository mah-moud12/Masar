using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Notification
{
    public class SendNotificationDTO
    {
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;
        public string ReceiverId { get; set; } = default!;
        public NotificationType Type { get; set; }
        public string? TargetId { get; set; }
    }

}

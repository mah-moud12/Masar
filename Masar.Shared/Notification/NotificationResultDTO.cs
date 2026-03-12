using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Notification
{
    public class NotificationResultDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;

        public bool IsRead { get; set; }
        public DateTime Sent_At { get; set; }

        public NotificationType Type { get; set; }
        public string? TargetId { get; set; }

        public string TimeAgo { get; set; } = default!;
    }
}

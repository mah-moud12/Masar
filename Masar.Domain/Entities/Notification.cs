using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Notification : BaseEntity<int>
    {
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;

        public bool IsRead { get; set; } = false;
        public DateTime Sent_At { get; set; } = DateTime.Now;
        //public DateTime? Read_At { get; set; }

        public NotificationType Type { get; set; }

        public string? TargetId { get; set; }
        public string ReceiverId { get; set; } = default!;
        public virtual ApplicationUser Receiver { get; set; } = null!;
    }
}

using Masar.Shared.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface INotificationService
    {
        public Task<bool> SendNotificationAsync(SendNotificationDTO notificationDto);
        public Task<IEnumerable<NotificationResultDTO>> GetUserNotificationsAsync(string userId);
        public Task MarkAsReadAsync(int notificationId);
        public Task<int> GetUnreadCountAsync(string userId);
    }
}

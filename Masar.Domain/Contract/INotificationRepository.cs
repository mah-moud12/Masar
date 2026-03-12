using Masar.Domain.Entities;
using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface INotificationRepository
    {
        public Task<bool> IsNotificationDuplicateAsync(string receiverId, NotificationType type, string targetId);
        Task<int> CountAsync(Expression<Func<Notification, bool>> predicate);
        public Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId);
    }
}

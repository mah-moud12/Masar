using Masar.Domain.Entities;
using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface INotificationRepository
    {
        Task<bool> IsNotificationDuplicateAsync(int receiverId, NotificationType type, string targetId);
        Task<int> CountAsync(Expression<Func<Notification, bool>> predicate);
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
    }
}
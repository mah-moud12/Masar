using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Repostories
{
    public class NotificationRepository:GenericRepository<Notification,int> ,INotificationRepository
    {
        private readonly MasarDbContext _dbContext;

        public NotificationRepository(MasarDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> CountAsync(Expression<Func<Notification, bool>> predicate)
        {
            return await _dbContext.Notifications.CountAsync(predicate);
        }

        public async Task<bool> IsNotificationDuplicateAsync(string receiverId, NotificationType type, string targetId)
        {
            return await _dbContext.Notifications
                .AnyAsync(n => n.ReceiverId == receiverId
                            && n.Type == type
                            && n.TargetId == targetId
                            && n.IsRead == false);
        }
        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _dbContext.Notifications
                .Where(n => n.ReceiverId == userId)
                .OrderByDescending(n => n.Sent_At)
                .ToListAsync();
        }

    }
}

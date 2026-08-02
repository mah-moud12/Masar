using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services_Abstraction;
using Masar.Shared.Notification;
using Microsoft.AspNetCore.Identity;

namespace Masar.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public NotificationService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        public async Task<bool> SendNotificationAsync(SendNotificationDTO notificationDto)
        {
            if (notificationDto == null)
                throw new ArgumentNullException(nameof(notificationDto), "Notification data cannot be null.");

            if (notificationDto.ReceiverId <= 0)
                throw new ArgumentException("Valid ReceiverId is required.");

            if (string.IsNullOrWhiteSpace(notificationDto.Title) || string.IsNullOrWhiteSpace(notificationDto.Content))
                throw new ArgumentException("Title and Content are required.");

            var isDuplicate = await unitOfWork.NotificationRepository.IsNotificationDuplicateAsync(
                notificationDto.ReceiverId,
                (NotificationType)notificationDto.Type,
                notificationDto.TargetId!);

            if (isDuplicate) throw new InvalidOperationException("Notification Already Exists");

            var notification = new Notification
            {
                Title = notificationDto.Title,
                Content = notificationDto.Content,
                ReceiverId = notificationDto.ReceiverId, 
                Type = (NotificationType)notificationDto.Type,
                TargetId = notificationDto.TargetId,
                Sent_At = DateTime.Now,
                IsRead = false
            };

            await unitOfWork.GetGenericRepository<Notification, int>().AddAsync(notification);
            var result = await unitOfWork.SaveChangesAsync() > 0;

            if (!result)
                throw new InvalidOperationException("Failed to save the notification.");

            return result;
        }

        public Task<int> GetUnreadCountAsync(int userId) 
        {
            return unitOfWork.NotificationRepository.CountAsync(n => n.ReceiverId == userId && !n.IsRead);
        }

        public async Task<IEnumerable<NotificationResultDTO>> GetUserNotificationsAsync(int userId) 
        {
            var notifications = await unitOfWork.NotificationRepository.GetUserNotificationsAsync(userId);

            var result = notifications.Select(n => new NotificationResultDTO
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                IsRead = n.IsRead,
                Sent_At = n.Sent_At,
                Type = (Shared.Enums.NotificationType)n.Type,
                TargetId = n.TargetId,
                TimeAgo = GetTimeAgo(n.Sent_At)
            });

            return result;
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var repo = unitOfWork.GetGenericRepository<Notification, int>();
            var notification = await repo.GetByIdAsync(notificationId);

            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            notification.IsRead = true;
            await unitOfWork.SaveChangesAsync();
        }

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;
            if (timeSpan.TotalMinutes < 1) return "Just now";
            if (timeSpan.TotalMinutes < 60) return $"{(int)timeSpan.TotalMinutes} minutes ago";
            if (timeSpan.TotalHours < 24) return $"{(int)timeSpan.TotalHours} hours ago";
            return dateTime.ToString("dd/MM/yyyy");
        }
    }
}
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.Notification;
using Masar.Shared.SOSAlertModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class SOSService : ISOSService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly ISOSHubService _sosHubService;

        public SOSService(IUnitOfWork unitOfWork, INotificationService notificationService, ISOSHubService sosHubService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _sosHubService = sosHubService;
        }

        public async Task<int> TriggerSOSAsync(CreateSOSRequestDTO requestDto)
        {
            if (requestDto is null)
                throw new ArgumentNullException(nameof(requestDto));

            var endUser = await FindApplicationUser<EndUser>(requestDto.EndUserId);

            var sosRepo = _unitOfWork.GetGenericRepository<SOS_Alert, int>();
            var sosAlert = new SOS_Alert
            {
                EndUser_Id = requestDto.EndUserId,
                Latitude = requestDto.Latitude,
                Longitude = requestDto.Longitude,
                CreateTime = DateTime.UtcNow,
                SOS_Status = SOS_Status.Open
            };

            await sosRepo.AddAsync(sosAlert);
            await _unitOfWork.SaveChangesAsync();

            await _sosHubService.AlertAdminsAsync(
                sosAlert.Id,
                endUser.Id,
                endUser.FullName,
                sosAlert.Latitude,
                sosAlert.Longitude
            );

            var adminRepo = _unitOfWork.GetGenericRepository<Admin, int>();
            var allAdmins = await adminRepo.GetAllAsync();

            foreach (var admin in allAdmins)
            {
                await _notificationService.SendNotificationAsync(new SendNotificationDTO
                {
                    ReceiverId = admin.Id,
                    Title = "SOS Alert",
                    Content = $"User {endUser.FullName} requires immediate assistance.",
                    Type = Shared.Enums.NotificationType.SOSAlert,
                    TargetId = sosAlert.Id.ToString()
                });
            }

            var liveSharedRepo = _unitOfWork.LiveSharedRepository;
            var caregiversRelations = await liveSharedRepo.GetCaregiversByUserIdAsync(endUser.Id);

            foreach (var relation in caregiversRelations)
            {
                if (relation.Caregiver != null)
                {
                    await _sosHubService.AlertCaregiverAsync(relation.Caregiver.ApplicationUserId, sosAlert.Id);
                }

                await _notificationService.SendNotificationAsync(new SendNotificationDTO
                {
                    ReceiverId = relation.Cav_Id,
                    Title = "SOS Alert",
                    Content = $"User {endUser.FullName} requires immediate assistance.",
                    Type = Shared.Enums.NotificationType.SOSAlert,
                    TargetId = sosAlert.Id.ToString()
                });
            }

            return sosAlert.Id;
        }

        public async Task ResolveSOSAsync(ResolveSOSDTO resolveDto)
        {
            if (resolveDto is null)
                throw new ArgumentNullException(nameof(resolveDto));

            var sosRepo = _unitOfWork.GetGenericRepository<SOS_Alert, int>();
            var sosAlert = await sosRepo.GetByIdAsync(resolveDto.SOSAlertId);

            if(sosAlert is null)
                throw new Exception($"SOS Alert with ID {resolveDto.SOSAlertId} not found.");

            if (sosAlert.SOS_Status == SOS_Status.Resolved || sosAlert.SOS_Status == SOS_Status.Canceled)
                throw new InvalidOperationException($"Cannot resolve alert. Current status is: {sosAlert.SOS_Status}");

            sosAlert.SOS_Status = SOS_Status.Resolved;
            sosRepo.Update(sosAlert);

            await _unitOfWork.SaveChangesAsync();

            await _sosHubService.ResolveAdminAlertAsync(sosAlert.Id);

            var endUser = await _unitOfWork.GetGenericRepository<EndUser, int>().GetByIdAsync(sosAlert.EndUser_Id);
            
            if (endUser != null)
                await _sosHubService.ResolveUserAlertAsync(endUser.ApplicationUserId, sosAlert.Id);

            var caregiversRelations = await _unitOfWork.LiveSharedRepository.GetCaregiversByUserIdAsync(sosAlert.EndUser_Id);
            
            foreach (var relation in caregiversRelations)
                if (relation.Caregiver != null)
                    await _sosHubService.ResolveCaregiverAlertAsync(relation.Caregiver.ApplicationUserId, sosAlert.Id);

            await _notificationService.SendNotificationAsync(new SendNotificationDTO
            {
                ReceiverId = sosAlert.EndUser_Id,
                Title = "SOS Resolved",
                Content = "Your SOS alert has been successfully resolved.",
                Type = Shared.Enums.NotificationType.SOSAlert,
                TargetId = sosAlert.Id.ToString()
            });
        }

        public async Task AcknowledgeSOSAsync(int SOSAlertId)
        {
            if (SOSAlertId <= 0)
                throw new ArgumentException("Invalid SOS Alert ID", nameof(SOSAlertId));

            var sosRepo = _unitOfWork.GetGenericRepository<SOS_Alert, int>();
            var sosAlert = await sosRepo.GetByIdAsync(SOSAlertId);

            if (sosAlert is null)
                throw new Exception($"SOS Alert with ID {SOSAlertId} not found.");

            if (sosAlert.SOS_Status != SOS_Status.Open)
                throw new InvalidOperationException($"Cannot acknowledge alert. Current status is: {sosAlert.SOS_Status}");

            sosAlert.SOS_Status = SOS_Status.Acknowledged;
            sosRepo.Update(sosAlert);
            await _unitOfWork.SaveChangesAsync();

            await _sosHubService.AcknowledgeAdminAlertAsync(sosAlert.Id);

            var endUser = await _unitOfWork.GetGenericRepository<EndUser, int>().GetByIdAsync(sosAlert.EndUser_Id);
            if (endUser != null)
            {
                await _sosHubService.AcknowledgeUserAlertAsync(endUser.ApplicationUserId, sosAlert.Id);
            }

            await _notificationService.SendNotificationAsync(new SendNotificationDTO
            {
                ReceiverId = sosAlert.EndUser_Id,
                Title = "SOS Acknowledged",
                Content = "The admin team has received your SOS and is taking action.",
                Type = Shared.Enums.NotificationType.SOSAlert,
                TargetId = sosAlert.Id.ToString()
            });

            var caregiversRelations = await _unitOfWork.LiveSharedRepository.GetCaregiversByUserIdAsync(sosAlert.EndUser_Id);
            foreach (var relation in caregiversRelations)
            {
                if (relation.Caregiver != null)
                    await _sosHubService.AcknowledgeCaregiverAlertAsync(relation.Caregiver.ApplicationUserId, sosAlert.Id);

                await _notificationService.SendNotificationAsync(new SendNotificationDTO
                {
                    ReceiverId = relation.Cav_Id,
                    Title = "SOS Update",
                    Content = $"The admin team is handling the SOS for user {endUser?.FullName ?? sosAlert.EndUser_Id.ToString()}.",
                    Type = Shared.Enums.NotificationType.SOSAlert,
                    TargetId = sosAlert.Id.ToString()
                });
            }
        }

        public async Task<IReadOnlyList<ActiveSOSAlertDTO>> GetActiveAlertsAsync()
        {
            var sosRepo = _unitOfWork.GetGenericRepository<SOS_Alert, int>();
            var userRepo = _unitOfWork.GetGenericRepository<EndUser, int>();

            var activeAlerts = await sosRepo.GetAllAsync(
                alert => alert.SOS_Status == SOS_Status.Open || alert.SOS_Status == SOS_Status.Acknowledged
            );

            var userIds = activeAlerts.Select(a => a.EndUser_Id).Distinct().ToList();
            var users = await userRepo.GetAllAsync(u => userIds.Contains(u.Id));

            var result = activeAlerts.Select(alert => new ActiveSOSAlertDTO
            {
                Id = alert.Id,
                EndUserId = alert.EndUser_Id,
                EndUserName = users.FirstOrDefault(u => u.Id == alert.EndUser_Id)?.FullName ?? "Unknown User",
                Latitude = alert.Latitude,
                Longitude = alert.Longitude,
                Status = alert.SOS_Status.ToString(),
                CreateTime = alert.CreateTime
            }).ToList();

            return result;
        }

        public async Task<IReadOnlyList<ActiveSOSAlertDTO>> GetCaregiverActiveAlertsAsync(int caregiverId)
        {
            var liveSharedRepo = _unitOfWork.LiveSharedRepository;
            var caregiverRelations = await liveSharedRepo.GetCaregiversByUserIdAsync(caregiverId);

            var linkedUserIds = caregiverRelations.Select(ls => ls.EndUser_Id).ToList();

            if (!linkedUserIds.Any())
                return new List<ActiveSOSAlertDTO>();

            var sosRepo = _unitOfWork.GetGenericRepository<SOS_Alert, int>();
            var userRepo = _unitOfWork.GetGenericRepository<EndUser, int>();

            var activeAlerts = await sosRepo.GetAllAsync(
                alert => linkedUserIds.Contains(alert.EndUser_Id) &&
                         (alert.SOS_Status == SOS_Status.Open || alert.SOS_Status == SOS_Status.Acknowledged)
            );

            var users = await userRepo.GetAllAsync(u => linkedUserIds.Contains(u.Id));

            var result = activeAlerts.Select(alert => new ActiveSOSAlertDTO
            {
                Id = alert.Id,
                EndUserId = alert.EndUser_Id,
                EndUserName = users.FirstOrDefault(u => u.Id == alert.EndUser_Id)?.FullName ?? "Unknown User",
                Latitude = alert.Latitude,
                Longitude = alert.Longitude,
                Status = alert.SOS_Status.ToString(),
                CreateTime = alert.CreateTime
            }).ToList();

            return result;
        }

        #region Helper Methods 
        private async Task<T> FindApplicationUser<T>(int entityId) where T : BaseEntity<int>, new()
        {
            var findApplicationUser = await _unitOfWork.GetGenericRepository<T, int>().GetByIdAsync(entityId);

            if (findApplicationUser is null)
                throw new UserNotFound(entityId);

            return findApplicationUser;
        }
        #endregion
    }
}
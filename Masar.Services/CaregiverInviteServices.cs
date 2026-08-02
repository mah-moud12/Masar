using AutoMapper;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.Enums;
using Masar.Shared.Invite;
using Masar.Shared.Notification;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class CaregiverInviteServices : ICaregiverInviteServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly INotificationService _notificationService;

        public CaregiverInviteServices(IUnitOfWork unitOfWork,UserManager<ApplicationUser> userManager,INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            this.userManager = userManager;
            _notificationService = notificationService;
        }
        public async Task<IEnumerable<GetCaregiverInviteDTO>> GetPendingInvitesAsync(int caregiverId)
        {
            var inviteRepo = _unitOfWork.GetGenericRepository<CaregiverInvite, int>();
            var userRepo = _unitOfWork.GetGenericRepository<EndUser, int>();

            var pendingInvites = await inviteRepo.GetAllAsync(i =>
                i.CaregiverId == caregiverId &&
                i.Status == InviteStatus.Pending
            );

            if (!pendingInvites.Any())
                return Enumerable.Empty<GetCaregiverInviteDTO>();
            var endUserIds = pendingInvites.Select(i => i.EndUserId).Distinct().ToList();

            var endUsers = await userRepo.GetAllAsync(u => endUserIds.Contains(u.Id));

            var result = pendingInvites.Select(i =>
            {
                var user = endUsers.FirstOrDefault(u => u.Id == i.EndUserId);

                return new GetCaregiverInviteDTO
                {
                    InviteId = i.Id,
                    EndUserName = user?.FullName ?? "Unknown", 
                    Relation = i.Relation.ToString(),
                    CreatedAt = i.CreateAt 
                };
            });

            return result;
        }
        public async Task<bool> SendInviteAsync(int EndUserId, InviteCaregiverDTO inviteCaregiver)
        {
            var caregiverRepo = _unitOfWork.GetGenericRepository<Caregiver, int>();
            var inviteRepo = _unitOfWork.GetGenericRepository<CaregiverInvite, int>();

            var caregiverIdentity = await userManager.FindByEmailAsync(inviteCaregiver.CaregiverEmail);
            if (caregiverIdentity is null)
                throw new InvalidOperationException("Caregiver must be registered before sending an invite.");

            var caregivers = await caregiverRepo.GetAllAsync(c => c.ApplicationUserId == caregiverIdentity.Id);
            var caregiver = caregivers.FirstOrDefault();

            if (caregiver is null)
                throw new InvalidOperationException("Caregiver profile not found.");

            var inviteExist = await inviteRepo.GetAllAsync(i =>
                i.EndUserId == EndUserId &&
                i.CaregiverId == caregiver.Id &&
                i.Status == InviteStatus.Pending);

            if (inviteExist.Any())
                throw new InvalidOperationException("An invite has already been sent to this caregiver and is pending.");

            var invite = new CaregiverInvite
            {
                EndUserId = EndUserId,
                CaregiverId = caregiver.Id,
                Relation = (Domain.Enums.CaregiverRelation)inviteCaregiver.CaregiverRelation,
                Status = InviteStatus.Pending,
            };

            await inviteRepo.AddAsync(invite);
            var result  =  await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                await _notificationService.SendNotificationAsync(new SendNotificationDTO
                {
                    Title = "New Caregiver Invitation",
                    Content = $"You have received a new invitation to be a caregiver.",
                    ReceiverId = caregiver.Id, 
                    Type = Shared.Enums.NotificationType.CaregiverInviteReceived, 
                    TargetId = invite.Id.ToString()
                });
            }
            return result;
        }

        public async Task AcceptInviteAsync(int inviteId)
        {
            var inviteRepo = _unitOfWork.GetGenericRepository<CaregiverInvite, int>();
            var liveSharedRepo = _unitOfWork.LiveSharedRepository;

            var invite = await inviteRepo.GetByIdAsync(inviteId);
            if (invite is null) throw new InviteNotFound(inviteId);

            if (invite.Status != InviteStatus.Pending)
                throw new InvalidOperation($"Cannot accept this invite. Current status is: {invite.Status}");

            invite.Status = InviteStatus.Accepted;
            inviteRepo.Update(invite);

            var liveSharedRecord = new LiveShared
            {
                EndUser_Id = invite.EndUserId,
                Cav_Id = invite.CaregiverId,
                Relation = invite.Relation
            };

            await liveSharedRepo.AddAsync(liveSharedRecord);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (!result)
                throw new InvalidOperation("Failed to update invite status or create shared record in the database.");

            var notificationDto = new SendNotificationDTO
            {
                Title = "Invitation Accepted",
                Content = $"Your invitation has been accepted by the caregiver. You are now connected.",
                ReceiverId = invite.EndUserId,
                Type = Shared.Enums.NotificationType.CaregiverInviteAccepted,
                TargetId = inviteId.ToString()
            };

            await _notificationService.SendNotificationAsync(notificationDto);
        }

        public async Task RejectInviteAsync(int inviteId)
        {
            var inviteRepo = _unitOfWork.GetGenericRepository<CaregiverInvite, int>();

            var invite = await inviteRepo.GetByIdAsync(inviteId);
            if (invite is null) throw new InviteNotFound(inviteId);

            if (invite.Status != InviteStatus.Pending)
                throw new InvalidOperationException($"Cannot reject this invite. Current status is: {invite.Status}");

            invite.Status = InviteStatus.Rejected;
            inviteRepo.Update(invite);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (!result)
                throw new InvalidOperationException("Failed to update invite status to Rejected.");

            var enUser = await _unitOfWork.GetGenericRepository<EndUser, int>().GetByIdAsync(invite.EndUserId);
            var notificationDto = new SendNotificationDTO
            {
                Title = "Invitation Rejected",
                Content = "Unfortunately, the caregiver has declined your invitation.",
                ReceiverId = invite.Id, 
                Type = Shared.Enums.NotificationType.CaregiverInviteRejected,
                TargetId = inviteId.ToString()
            };

            await _notificationService.SendNotificationAsync(notificationDto);
        }
    }
}

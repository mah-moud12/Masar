using AutoMapper;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Services_Abstraction;
using Masar.Shared.UserModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Masar.Services
{
    public class CaregiverServices : ICaregiverServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public CaregiverServices(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<UserDTO>> GetAllIUserByCaregiverId(int caregiverId)
        {
            var sharedRecords = await _unitOfWork.LiveSharedRepository.GetEndUsersByCaregiverIdAsync(caregiverId);

            if (sharedRecords == null || !sharedRecords.Any())
                return Enumerable.Empty<UserDTO>();

            var users = sharedRecords.Select(ls => ls.EndUser).ToList();

            var userDTOs = _mapper.Map<IEnumerable<EndUser>, IEnumerable<UserDTO>>(users).ToList();

            var applicationUserIds = users.Select(u => u.ApplicationUserId).ToList();
            var userIdentities = await _userManager.Users
                .Where(u => applicationUserIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            for (int i = 0; i < userDTOs.Count; i++)
            {
                var currentEndUser = users[i];

                userDTOs[i].CountTrip = currentEndUser.DriverRequests?.Count ?? 0;

                if (userIdentities.TryGetValue(currentEndUser.ApplicationUserId, out var identity))
                {
                    userDTOs[i].Email = identity.Email ?? string.Empty;
                    userDTOs[i].Phone = identity.PhoneNumber ?? string.Empty;
                }

                userDTOs[i].JoinDate = currentEndUser.CreateAt;
            }
            return userDTOs;
        }
    }
}
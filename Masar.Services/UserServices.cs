using AutoMapper;
using AutoMapper.Execution;
using GymManagmentBLL.Services.AttachmentService;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services.Specifications;
using Masar.Services_Abstraction;
using Masar.Shared;
using Masar.Shared.UserModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Masar.Services
{
    
    public class UserServices : IUserServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IAttachmentService _attachmentService;
        private readonly IGenericRepository<EndUser, int> _repo;
        public UserServices(IUnitOfWork unitOfWork, IMapper mapper,UserManager<ApplicationUser> userManager,IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.userManager = userManager;
            _attachmentService = attachmentService;
            _repo = _unitOfWork.GetGenericRepository<EndUser, int>();
        }
        public async Task<IEnumerable<UserDTO>> GetAllUserAsync(EndUserQueryParams queryParams)
        {
            var spec = new EndUserWithDriverSpecification(queryParams);
            var users = await _repo.GetAllAsync(spec);
            //if (users is null || !users.Any())
            //    return ;
                //throw new UserNotFound();

            var userDTOs = _mapper.Map<IEnumerable<EndUser>, IEnumerable<UserDTO>>(users).ToList();
            var ApplicationUserIds = users.Select(u => u.ApplicationUserId).ToList();

            var userIdentities = await userManager.Users.Where(u=>ApplicationUserIds.Contains(u.Id)).ToDictionaryAsync(u=>u.Id);
            
            var endUsers = users.ToList();
            
            if (userDTOs.Any() && (userIdentities is not null && userIdentities.Any()))
            {
                for(int i =0;i< userDTOs.Count; i++)
                {
                    userDTOs[i].CountTrip = endUsers[i].DriverRequests.Count;
                    if (userIdentities.TryGetValue(endUsers[i].ApplicationUserId,out var application))
                    {
                        userDTOs[i].Email = application.Email!;
                        userDTOs[i].Phone = application.PhoneNumber!;
                    }
                    userDTOs[i].JoinDate = endUsers[i].CreateAt;
                }
            }
            return userDTOs;
        }
        public async Task<UserDTO?> GetUserDetailsAsync(int id)
        {
            var spec = new EndUserWithDriverSpecification(id);
            var user = await _repo.GetByIdAsync(spec);

            if (user is null)
                throw new UserNotFound(id);

            var userDTO = _mapper.Map<EndUser, UserDTO>(user);

            if (!string.IsNullOrEmpty(user.ApplicationUserId))
            {
                var userIdentity = await userManager.FindByIdAsync(user.ApplicationUserId);
                if (userIdentity is not null)
                {
                    userDTO.Email = userIdentity.Email!;
                    userDTO.Phone = userIdentity.PhoneNumber!;
                    userDTO.Role = "EndUser";
                }
            }
            userDTO.Photo = user.PersonalPhoto;
            userDTO.CountTrip = user.DriverRequests.Count;
            userDTO.DriverName = user.DriverRequests.FirstOrDefault()?.Driver?.FullName ?? "No Driver";
            return userDTO;
        }
        public async Task<bool> AddUserAsync(CreateEndUserDTO createDTO)
        {

            var isEmailOrPhoneExist = userManager.Users.FirstOrDefault(u => u.Email == createDTO.Email || u.PhoneNumber == createDTO.Phone);

            if (isEmailOrPhoneExist is not null)
                return false;
                //throw new InvalidOperation("User with the same Email Or Phone.");


            var EndUserIdentity = new ApplicationUser
            {
                FullName = createDTO.FullName,
                UserName = createDTO.Email.Split('@')[0],
                Email = createDTO.Email,
                PhoneNumber = createDTO.Phone
            };

            var password = string.IsNullOrEmpty(createDTO.Password) ? "P@ssw0rd" : createDTO.Password;

            var result  = await userManager.CreateAsync(EndUserIdentity,password);
            if (!result.Succeeded)
                return false;
                    //throw new InvalidOperation("Failed Add To Identity.");

            await userManager.AddToRoleAsync(EndUserIdentity, "EndUser");

            var user = _mapper.Map<CreateEndUserDTO, EndUser>(createDTO);
            user.ApplicationUserId = EndUserIdentity.Id;
            user.AccountStatus = AccountStatus.Active;


            var photoName = _attachmentService.UploadAttachmentAsync("EndUsers", createDTO.Photo!);
            if (photoName is null)
                throw new InvalidOperation("Check Your Photo.");
            user.PersonalPhoto = photoName;

            await _unitOfWork.GetGenericRepository<EndUser, int>().AddAsync(user);

            var isCreated  =  await _unitOfWork.SaveChangesAsync()>0;
            if (!isCreated)
            {
                _attachmentService.Delete(photoName, "Members");
                await userManager.DeleteAsync(EndUserIdentity);
                throw new InvalidOperation("Failed Add User To Identity.");
            }

            return isCreated;
        }

        public async Task<UserUpdateViewModelDTO?> GetUserTOUpdate(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if(user is null )
                throw new UserNotFound(id);

            var userDTO = _mapper.Map<EndUser, UserUpdateViewModelDTO>(user);

            var EndUserIdentity =await userManager.FindByIdAsync(user.ApplicationUserId);
            
            if(EndUserIdentity is null)
                throw new InvalidOperation("Identity data missing for this user.");

            userDTO.Email = EndUserIdentity.Email!;
            userDTO.Phone = EndUserIdentity.PhoneNumber!;
            userDTO.Role = "EndUser";
            return userDTO;
        }
        public async Task<bool> UpdateUser(int id, UserUpdateViewModelDTO userUpdateView)
        {
            #region MyRegion
            //var user = await _repo.GetByIdAsync(id);
            //if (user is null) throw new UserNotFound(id);

            //var isEmailOrPhoneExist = await _repo.GetAllAsync(u => (
            //                                           u.Email == userUpdateView.Email || u.Phone == userUpdateView.Phone) &&
            //                                           u.Id != id);
            //if (isEmailOrPhoneExist.Any())
            //    throw new InvalidOperation("User with the same Email, Phone InvalidOperationToAddOrUpdate");

            //_mapper.Map(userUpdateView, user);
            //_repo.Update(user);
            //return await _unitOfWork.SaveChangesAsync() > 0; 
            #endregion
            if (userUpdateView is null)
                return false;
                //throw new InvalidOperation("Check The Vcalidation");

            var user = await _repo.GetByIdAsync(id);
            if (user is null) throw new UserNotFound(id);

            var isEmailOrPhoneExist = await userManager.Users.FirstOrDefaultAsync(u => (u.Email == userUpdateView.Email || u.PhoneNumber == userUpdateView.Phone) && u.Id !=user.ApplicationUserId );

            if (isEmailOrPhoneExist is not null)
                return false;
                //throw new InvalidOperation("User with the same Email, Phone InvalidOperationToAddOrUpdate");


            var userIdentity  = await userManager.FindByIdAsync(user.ApplicationUserId);
            if(userIdentity is  null)
                throw new UserNotFound(id);


            userIdentity.Email = userUpdateView.Email;
            userIdentity.PhoneNumber = userUpdateView.Phone;
            userIdentity.FullName = userUpdateView.FullName;
            var isUpdated =  await userManager.UpdateAsync(userIdentity);

            if(!isUpdated.Succeeded)
            {
                var error = isUpdated.Errors.FirstOrDefault()?.Description ?? "Failed to update user.";
                throw new InvalidOperation(error);
            }

            _mapper.Map(userUpdateView, user);
            _repo.Update(user);
            
            return await _unitOfWork.SaveChangesAsync()>0;
        }
        public async Task<bool> DeleteUserAsync(int id)
        {

            EndUser? user = await _repo.GetByIdAsync(id) ?? throw new UserNotFound(id);

            var EndUserIdentity = await userManager.FindByIdAsync(user.ApplicationUserId);
            if(EndUserIdentity is null)
                throw new UserNotFound(id);


            if (user.AccountStatus == AccountStatus.Active)
                return false;
                //throw new InvalidOperation("This user account is currently active and cannot be deleted. Please deactivate the account first.");
            
            var EndUserIdentityIsDeleted = await userManager.DeleteAsync(EndUserIdentity);
            if (!EndUserIdentityIsDeleted.Succeeded)
                return false;
                //throw new InvalidOperation("Unable to delete this user account. Please ensure the account is deactivated and all pending requests are resolved before trying again.\"");

            _repo.Delete(user);
             return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<int> GetCountOfEndUsers()
          => await _repo.CountAsync();
    }
}

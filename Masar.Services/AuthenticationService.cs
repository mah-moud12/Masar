using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.Enums;
using Masar.Shared.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticationService(UserManager<ApplicationUser> userManager,IUnitOfWork unitOfWork)
        {
            this.userManager = userManager;
            _unitOfWork = unitOfWork;
        }
        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            var User =await userManager.FindByEmailAsync(loginDTO.Email);
            if (User is null)
                throw new UserNotFound(); // [WIP]

            var PasswordIsValid =await userManager.CheckPasswordAsync(User, loginDTO.Password);
            if (!PasswordIsValid)
                throw new InvalidOperation("Password Is InCorrect");
            return new AuthResponseDTO()
            {
                FullName = User.FullName,
                Email = User.Email!,
                Token = "Token"
            };
        }
        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var User = new ApplicationUser()
            {
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                UserName = registerDTO.Email.Split('@')[0],
                PhoneNumber = registerDTO.Phone
            };
            var identityResult =await userManager.CreateAsync(User,registerDTO.Password);

            if(identityResult.Succeeded)
            {
                if (registerDTO.TypeOfUser == TypeOfUser.Enduser)
                {
                    var UserDataApp = new EndUser()
                    {
                        Addresses = new Address()
                        {
                            City = registerDTO.City,
                            Country = registerDTO.Country,
                            Street = registerDTO.Street,
                        },
                        DateOfBirth = registerDTO.DateOfBirth,
                        FullName = registerDTO.FullName,
                        ApplicationUserId = User.Id,
                    };
                    await _unitOfWork.GetGenericRepository<EndUser, int>().AddAsync(UserDataApp);
                }
                else if (registerDTO.TypeOfUser == TypeOfUser.Caregivcer)
                {
                    var UserDataApp = new Caregiver()
                    {
                        Addresses = new Address()
                        {
                            City = registerDTO.City,
                            Country = registerDTO.Country,
                            Street = registerDTO.Street,
                        },
                        DateOfBirth = registerDTO.DateOfBirth,
                        FullName = registerDTO.FullName,
                        ApplicationUserId = User.Id,
                    };
                    await _unitOfWork.GetGenericRepository<Caregiver, int>().AddAsync(UserDataApp);
                }
                else if (registerDTO.TypeOfUser == TypeOfUser.Driver)
                {
                    var UserDataApp = new Driver()
                    {
                        Addresses = new Address()
                        {
                            City = registerDTO.City,
                            Country = registerDTO.Country,
                            Street = registerDTO.Street,
                        },
                        DateOfBirth = registerDTO.DateOfBirth,
                        FullName = registerDTO.FullName,
                        ApplicationUserId = User.Id,
                    };
                    await _unitOfWork.GetGenericRepository<Driver, int>().AddAsync(UserDataApp);
                }
                var isCreate = await _unitOfWork.SaveChangesAsync() > 0;

                if (!isCreate)
                    throw new InvalidOperation("The Process Invalid");
            }
            else
               throw new InvalidOperation("The Process Invalid");



            return new AuthResponseDTO()
            {
                FullName = User.FullName,
                Email = User.Email,
                Token = "Token"
            };
        }
    }
}

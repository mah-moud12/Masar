using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.DriverModel;
using Masar.Shared.Enums;
using Masar.Shared.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration configuration;

        public AuthenticationService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            this.userManager = userManager;
            this._unitOfWork = unitOfWork;
            this.configuration = configuration;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            var user = await userManager.FindByEmailAsync(loginDTO.Email);
            if (user is null)
                throw new UserNotFound();

            var passwordIsValid = await userManager.CheckPasswordAsync(user, loginDTO.Password);
            if (!passwordIsValid)
                throw new InvalidOperationException("Password Is InCorrect");

            user.LastActivityDate = DateTime.Now;
            await userManager.UpdateAsync(user);

            var roles = await userManager.GetRolesAsync(user);
            int entityId = await GetEntityIdAsync(user.Id, roles.FirstOrDefault()!);

            var token = await CreateTokenAsync(user);

            return new AuthResponseDTO()
            {
                FullName = user.FullName,
                Email = user.Email!,
                Token = token,
                UserId = entityId
            };
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            if (registerDTO.TypeOfUser == TypeOfUser.Driver)
            {
                throw new InvalidOperationException("Driver registration is not allowed here. Please use the driver request submission endpoint.");
            }

            var user = new ApplicationUser()
            {
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                UserName = registerDTO.Email.Split('@')[0],
                PhoneNumber = registerDTO.Phone
            };

            var identityResult = await userManager.CreateAsync(user, registerDTO.Password);

            if (identityResult.Succeeded)
            {
                var address = new Address()
                {
                    City = registerDTO.City,
                    Country = registerDTO.Country,
                    Street = registerDTO.Street,
                };

                if (registerDTO.TypeOfUser == TypeOfUser.Enduser)
                {
                    var endUser = new EndUser()
                    {
                        Addresses = address,
                        DateOfBirth = registerDTO.DateOfBirth,
                        FullName = registerDTO.FullName,
                        ApplicationUserId = user.Id,
                        AccountStatus = (Domain.Enums.AccountStatus)TypeOfUser.Enduser
                    };
                    await userManager.AddToRoleAsync(user, "EndUser");
                    await _unitOfWork.GetGenericRepository<EndUser, int>().AddAsync(endUser);
                }
                else if (registerDTO.TypeOfUser == TypeOfUser.Caregivcer)
                {
                    var caregiver = new Caregiver()
                    {
                        Addresses = address,
                        DateOfBirth = registerDTO.DateOfBirth,
                        FullName = registerDTO.FullName,
                        ApplicationUserId = user.Id,
                        AccountStatus = (Domain.Enums.AccountStatus)TypeOfUser.Enduser
                    };
                    await userManager.AddToRoleAsync(user, "Caregiver");
                    await _unitOfWork.GetGenericRepository<Caregiver, int>().AddAsync(caregiver);
                }

                var isSaveSuccessful = await _unitOfWork.SaveChangesAsync() > 0;
                if (!isSaveSuccessful)
                    throw new InvalidOperationException("Failed to save user profile data.");

                var roles = await userManager.GetRolesAsync(user);
                int entityId = await GetEntityIdAsync(user.Id, roles.FirstOrDefault()!);
                var token = await CreateTokenAsync(user);

                return new AuthResponseDTO()
                {
                    FullName = user.FullName,
                    Email = user.Email,
                    Token = token,
                    UserId = entityId
                };
            }

            throw new InvalidOperationException("Identity creation failed: " + string.Join(", ", identityResult.Errors.Select(e => e.Description)));
        }

        public async Task<bool> SubmitDriverRequestAsync(CreateDriverDTO createDTO)
        {
            var isUserExist = await userManager.Users
                .FirstOrDefaultAsync(u => u.Email == createDTO.Email || u.PhoneNumber == createDTO.Phone);

            if (isUserExist is not null)
                throw new InvalidOperationException("An account with this email or phone number already exists.");

            var pendingRequests = await _unitOfWork.GetGenericRepository<DriverRequest, int>()
                .GetAllAsync(r => (r.Email == createDTO.Email || r.Phone == createDTO.Phone) && r.Status == Domain.Enums.DriverRequestStatus.Pending);

            if (pendingRequests.Any())
                throw new InvalidOperationException("You already have a pending request. Please wait for admin approval.");

            var driverRequest = new DriverRequest
            {
                FullName = createDTO.FullName,
                Email = createDTO.Email,
                Password = createDTO.Password,
                Phone = createDTO.Phone,
                City = createDTO.City,
                Street = createDTO.Street,
                Country = createDTO.Country,
                ModelCar = createDTO.ModelCar,
                LicensePlate = createDTO.LicensePlate,
                YearModel = createDTO.YearModel,
                VehicleType = (Domain.Enums.VehicleType)createDTO.VehicleType,
                Licences = createDTO.Licences,
                ExpireYear = createDTO.ExpireYear,
                DrivingExperience = createDTO.DrivingExperience,
                PersonalPhoto = createDTO.PersonalPhoto,
                PhotoCar = createDTO.PhotoCar,
                CarLicensePhoto = createDTO.CarLicensePhoto,
                DriveLicensePhoto = createDTO.DriveLicensePhoto,
                DrugTestPhoto = createDTO.DrugTestPhoto,
                NationalId = createDTO.NationalId,
                CriminalRecord = createDTO.CriminalRecord,
                Status = Domain.Enums.DriverRequestStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.GetGenericRepository<DriverRequest, int>().AddAsync(driverRequest);

            var isCreated = await _unitOfWork.SaveChangesAsync() > 0;

            return isCreated;
        }

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var roles = await userManager.GetRolesAsync(user);
            int entityId = await GetEntityIdAsync(user.Id, roles.FirstOrDefault()!);

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName!),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim("id", entityId.ToString())
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var secretKey = configuration["JWTOptions:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWTOptions:Issuer"],
                audience: configuration["JWTOptions:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<int> GetEntityIdAsync(string applicationUserId, string role)
        {
            if (string.IsNullOrEmpty(role)) return 0;

            if (role.Equals("EndUser", StringComparison.OrdinalIgnoreCase))
            {
                var repo = await _unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.ApplicationUserId == applicationUserId);
                return repo.FirstOrDefault()?.Id ?? 0;
            }
            if (role.Equals("Driver", StringComparison.OrdinalIgnoreCase))
            {
                var repo = await _unitOfWork.GetGenericRepository<Driver, int>().GetAllAsync(d => d.ApplicationUserId == applicationUserId);
                return repo.FirstOrDefault()?.Id ?? 0;
            }
            if (role.Equals("Caregiver", StringComparison.OrdinalIgnoreCase))
            {
                var repo = await _unitOfWork.GetGenericRepository<Caregiver, int>().GetAllAsync(c => c.ApplicationUserId == applicationUserId);
                return repo.FirstOrDefault()?.Id ?? 0;
            }

            return 0;
        }
    }
}
using AutoMapper;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.DriverModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class DriverServices : IDriverServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<Driver, int> _repo;

        public DriverServices(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _repo = _unitOfWork.GetGenericRepository<Driver, int>();
        }

        public async Task<IEnumerable<DriverDTO>?> GetAllDriverAsync()
        {
            var drivers = await _repo.GetAllAsync();
            if (drivers is null || !drivers.Any())
                throw new DriverNotFound();

            var driverDTOs = _mapper.Map<IEnumerable<Driver>, IEnumerable<DriverDTO>>(drivers).ToList();
            var applicationUserIds = drivers.Select(d => d.ApplicationUserId).ToList();

            var driverIdentities = await _userManager.Users.Where(u => applicationUserIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var driverList = drivers.ToList();

            if (driverDTOs.Any() && (driverIdentities is not null && driverIdentities.Any()))
            {
                for (int i = 0; i < driverDTOs.Count; i++)
                {
                    if (driverIdentities.TryGetValue(driverList[i].ApplicationUserId, out var application))
                    {
                        driverDTOs[i].Email = application.Email!;
                        driverDTOs[i].Phone = application.PhoneNumber!;
                    }
                }
            }

            return driverDTOs;
        }

        public async Task<DriverDTO?> GetDriverDetailsAsync(int id)
        {
            var driver = await _repo.GetByIdAsync(id);
            if (driver is null) throw new DriverNotFound(id);

            var driverDTO = _mapper.Map<Driver, DriverDTO>(driver);

            if (!string.IsNullOrEmpty(driver.ApplicationUserId))
            {
                var userIdentity = await _userManager.FindByIdAsync(driver.ApplicationUserId);
                if (userIdentity is not null)
                {
                    driverDTO.Email = userIdentity.Email!;
                    driverDTO.Phone = userIdentity.PhoneNumber!;
                }
            }
            return driverDTO;
        }

        public async Task<bool> AddDriverAsync(CreateDriverDTO createDTO)
        {
            var isEmailOrPhoneExist = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Email == createDTO.Email || u.PhoneNumber == createDTO.Phone);

            if (isEmailOrPhoneExist is not null)
                throw new InvalidOperation("Driver with the same Email or Phone already exists.");

            var driverIdentity = new ApplicationUser
            {
                FullName = createDTO.FullName,
                UserName = createDTO.Email.Split('@')[0],
                Email = createDTO.Email,
                PhoneNumber = createDTO.Phone
            };

            var result = await _userManager.CreateAsync(driverIdentity, createDTO.Password);
            if (!result.Succeeded)
            {
                var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to add driver to Identity.";
                throw new InvalidOperation(error);
            }

            await _userManager.AddToRoleAsync(driverIdentity, "Driver");

            var driver = _mapper.Map<CreateDriverDTO, Driver>(createDTO); 
            driver.ApplicationUserId = driverIdentity.Id;

            await _repo.AddAsync(driver);

            var isCreated = await _unitOfWork.SaveChangesAsync() > 0;

            if (!isCreated)
            {
                await _userManager.DeleteAsync(driverIdentity);
                throw new InvalidOperation("Failed to save driver data to database.");
            }

            return isCreated;
        }

        public async Task<DriverUpdateViewModelDTO?> GetDriverTOUpdateAsync(int id)
        {
            var driver = await _repo.GetByIdAsync(id);
            if (driver is null) throw new DriverNotFound(id);

            var driverDTO = _mapper.Map<Driver, DriverUpdateViewModelDTO>(driver);
            var driverIdentity = await _userManager.FindByIdAsync(driver.ApplicationUserId);
            if (driverIdentity is null)
                throw new InvalidOperation("Identity data missing for this driver.");

            driverDTO.Email = driverIdentity.Email!;
            driverDTO.Phone = driverIdentity.PhoneNumber!;
            return driverDTO;
        }

        public async Task<bool> UpdateDriverAsync(int id, DriverUpdateViewModelDTO driverUpdateView)
        {
            var driver = await _repo.GetByIdAsync(id);
            if (driver is null) throw new DriverNotFound(id);

            var isEmailOrPhoneExist = await _userManager.Users.FirstOrDefaultAsync(u => (u.Email == driverUpdateView.Email || u.PhoneNumber == driverUpdateView.Phone) && u.Id != driver.ApplicationUserId);
            if (isEmailOrPhoneExist is not null)
                throw new InvalidOperation("Driver with the same Email or Phone already exists.");

            var userIdentity = await _userManager.FindByIdAsync(driver.ApplicationUserId);
            if (userIdentity is null) throw new DriverNotFound(id);

            userIdentity.Email = driverUpdateView.Email;
            userIdentity.PhoneNumber = driverUpdateView.Phone;
            userIdentity.FullName = driverUpdateView.FullName;

            var isUpdated = await _userManager.UpdateAsync(userIdentity);
            if (!isUpdated.Succeeded)
                throw new InvalidOperation(isUpdated.Errors.FirstOrDefault()?.Description ?? "Failed to update driver.");

            _mapper.Map(driverUpdateView, driver);
            _repo.Update(driver);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateVehicleDetailsAsync(int id, UpdateVehicleDetailsDTO vehicleDetailsDTO)
        {
            var driver = await _repo.GetByIdAsync(id);
            if (driver is null) throw new DriverNotFound(id);

            _mapper.Map(vehicleDetailsDTO, driver);

            _repo.Update(driver);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteDriverAsync(int id)
        {

            var driver = await _repo.GetByIdAsync(id) ?? throw new DriverNotFound(id);

            var driverIdentity = await _userManager.FindByIdAsync(driver.ApplicationUserId);
            if (driverIdentity is null)
            {
                _repo.Delete(driver);
                return  await _unitOfWork.SaveChangesAsync() > 0;
            }
            

            if (driver.AccountStatus == AccountStatus.Active)
                throw new InvalidOperation("This driver account is currently active and cannot be deleted. Please deactivate it first.");

            var result = await _userManager.DeleteAsync(driverIdentity);
            if (!result.Succeeded)
                throw new InvalidOperation("Unable to delete driver account.");

            _repo.Delete(driver);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
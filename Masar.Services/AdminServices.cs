using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Masar.Services_Abstraction;
using Masar.Shared.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Masar.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public AdminService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<DriverRequestDTO>> GetAllDriverRequestsAsync(DriverRequestQueryParams queryParams)
        {
            var spec = new DriverRequestSpecification(queryParams);

            var requests = await _unitOfWork.GetGenericRepository<DriverRequest, int>()
                                           .GetAllAsync(spec);

            return requests.Select(r => new DriverRequestDTO
            {
                Id = r.Id,
                FullName = r.FullName,
                Email = r.Email,
                Phone = r.Phone,
                City = r.City,
                Country = r.Country,
                CreatedAt = r.CreatedAt,
                Status = (Shared.Enums.DriverRequestStatus)r.Status
            }).ToList();
        }

        public async Task<IEnumerable<DriverRequestDTO>> GetPendingDriverRequestsAsync(DriverRequestQueryParams queryParams)
            => await GetDriverRequestsByStatusAsync(queryParams, DriverRequestStatus.Pending);

        public async Task<IEnumerable<DriverRequestDTO>> GetApprovedDriverRequestsAsync(DriverRequestQueryParams queryParams)
            => await GetDriverRequestsByStatusAsync(queryParams, DriverRequestStatus.Approval);

        public async Task<IEnumerable<DriverRequestDTO>> GetRejectedDriverRequestsAsync(DriverRequestQueryParams queryParams)
            => await GetDriverRequestsByStatusAsync(queryParams, DriverRequestStatus.Rejection);

        public async Task<DriverRequestDTO?> GetDriverRequestByIdAsync(int requestId)
        {
            var request = await _unitOfWork.GetGenericRepository<DriverRequest, int>().GetByIdAsync(requestId);

            if (request == null)
                return null;

            return new DriverRequestDTO
            {
                Id = request.Id,
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                Street = request.Street,
                City = request.City,
                Country = request.Country,
                DateOfBirth = request.DateOfBirth,
                CreatedAt = request.CreatedAt,
                Status = (Shared.Enums.DriverRequestStatus)request.Status,

                ModelCar = request.ModelCar,
                LicensePlate = request.LicensePlate,
                YearModel = request.YearModel,
                VehicleType = (Shared.Enums.VehicleType)request.VehicleType, 
                DrivingExperience = request.DrivingExperience,

                PersonalPhoto = request.PersonalPhoto,
                PhotoCar = request.PhotoCar,
                NationalId = request.NationalId,
                DrugTestPhoto = request.DrugTestPhoto,
                CriminalRecord = request.CriminalRecord,
                CarLicensePhoto = request.CarLicensePhoto,
                DriveLicensePhoto = request.DriveLicensePhoto,

                ExpireYear = request.ExpireYear,
                Licences = request.Licences
            };
        }
        public async Task<bool> ApproveDriverAsync(int requestId)
        {
            var request = await _unitOfWork.GetGenericRepository<DriverRequest, int>().GetByIdAsync(requestId);

            if (request == null || request.Status != DriverRequestStatus.Pending)
                return false;

            var user = new ApplicationUser
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email.Split('@')[0],
                PhoneNumber = request.Phone
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Driver");

                var driver = new Driver
                {
                    FullName = request.FullName,
                    ApplicationUserId = user.Id,
                    Addresses = new Address
                    {
                        City = request.City,
                        Country = request.Country,
                        Street = request.Street
                    },
                    DateOfBirth = request.DateOfBirth,
                    AccountStatus = AccountStatus.Active
                };

                await _unitOfWork.GetGenericRepository<Driver, int>().AddAsync(driver);

                request.Status = DriverRequestStatus.Approval;
                await _unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task RejectDriverAsync(int requestId)
        {
            var request = await _unitOfWork.GetGenericRepository<DriverRequest, int>().GetByIdAsync(requestId);

            if (request != null)
            {
                request.Status = DriverRequestStatus.Rejection;
                await _unitOfWork.SaveChangesAsync();
            }
        }
        #region HelperMethod
        private async Task<IEnumerable<DriverRequestDTO>> GetDriverRequestsByStatusAsync(DriverRequestQueryParams queryParams, DriverRequestStatus? status = null)
        {
            var spec = new DriverRequestSpecification(queryParams, status);

            var requests = await _unitOfWork.GetGenericRepository<DriverRequest, int>()
                                           .GetAllAsync(spec);

            return requests.Select(r => new DriverRequestDTO
            {
                Id = r.Id,
                FullName = r.FullName,
                Email = r.Email,
                Phone = r.Phone,
                City = r.City,
                Country = r.Country,
                CreatedAt = r.CreatedAt,
                Status = (Shared.Enums.DriverRequestStatus)r.Status
            }).ToList();
        }
        #endregion
    }
}
using AutoMapper;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Services.Exceptions;
using Masar.Services.Specifications;
using Masar.Services_Abstraction;
using Masar.Shared.BookingModel;
using Masar.Shared.Enums;
using Masar.Shared.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripType = Masar.Shared.Enums.TripType;

namespace Masar.Services
{
    public class TripService : ITripService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly ITripHubService _tripHubService;

        public TripService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService, ITripHubService tripHubService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notificationService = notificationService;
            _tripHubService = tripHubService;
        }

        public async Task<int> RequestTripAsync(CreateTripDTO createTripDTO)
        {
            if (createTripDTO is null)
                throw new ArgumentNullException(nameof(createTripDTO), "Trip data cannot be null.");

            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();

            var activeStatuses = new[] {
                                TripStatus.Pending,
                                TripStatus.Accepted,
                                TripStatus.Arrived,
                                TripStatus.InProgress
                            };

            var activeTrips = await tripRepo.GetAllAsync(t =>
                t.EndUserId == createTripDTO.EndUserId &&
                activeStatuses.Contains(t.Status));

            if (activeTrips.Any())
            {
                throw new InvalidOperationException("You already have an active trip.");
            }

            var trip = _mapper.Map<CreateTripDTO, Trip>(createTripDTO);

            trip.Status = createTripDTO.TripType == TripType.Walk ? TripStatus.InProgress : TripStatus.Pending;

            if (createTripDTO.TripType == TripType.Walk)
            {
                trip.AcceptedAt = DateTime.UtcNow;
                trip.EstimatedPrice = 0;
            }

            await tripRepo.AddAsync(trip);
            await _unitOfWork.SaveChangesAsync();

            if (trip.TripType == (Domain.Enums.TripType)TripType.Ride)
                await _tripHubService.NotifyNewTripAsync(trip.Id);

            return trip.Id;
        }
        public async Task AcceptTripAsync(int tripId, int driverId)
        {

            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();
            var trip = await tripRepo.GetByIdAsync(tripId);

            if (trip is null) throw new TripNotFound(tripId);

            if (trip.TripType == (Domain.Enums.TripType)TripType.Walk)
                throw new InvalidOperationException("This operation is not valid for walking trips.");

            if (trip.Status != TripStatus.Pending) throw new InvalidOperation("Trip is not pending.");

            trip.Status = TripStatus.Accepted;
            trip.DriverId = driverId;
            trip.AcceptedAt = DateTime.UtcNow;

            tripRepo.Update(trip);
            await _unitOfWork.SaveChangesAsync();

            var applicationUser = await FindApplicationUser<EndUser>(trip.EndUserId);

            await _tripHubService.UpdateTripStatusAsync(applicationUser.ApplicationUserId, trip.Status.ToString(), trip.Id);

            await _notificationService.SendNotificationAsync(new SendNotificationDTO
            {
                ReceiverId = trip.EndUserId, 
                Title = "TripAccepted_Title",
                Content = "Driver Is On The Way",
                Type = Shared.Enums.NotificationType.TripAccepted,
                TargetId = trip.Id.ToString()
            });
        }

        public async Task UpdateTripAsync(UpdateTripStatusDTO updateDto)
        {
            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();
            var trip = await tripRepo.GetByIdAsync(updateDto.TripId);

            if (trip is null)
                throw new TripNotFound(updateDto.TripId);

            if (trip.TripType == (Domain.Enums.TripType)TripType.Walk)
                throw new InvalidOperationException("This operation is not valid for walking trips.");


            if (updateDto.DriverId != trip.DriverId)
                throw new InvalidOperation("Driver is not assigned to this trip.");

            if (updateDto.Status == BookingStatus.Completed)
                throw new InvalidOperation("Use FinishTrip endpoint to complete the trip.");

            if (updateDto.Status == BookingStatus.Arrived)
            {
                if (updateDto.CurrentLat.HasValue && updateDto.CurrentLon.HasValue)
                {
                    var distance = CalculateDistance(
                        updateDto.CurrentLat.Value,
                        updateDto.CurrentLon.Value,
                        trip.PickupLatitude,
                        trip.PickupLongitude);

                    if (distance > 0.5)
                        throw new InvalidOperation("You are too far from the pickup location.");
                }
            }

            bool isValid = updateDto.Status switch
            {
                BookingStatus.Arrived => trip.Status == TripStatus.Accepted,
                BookingStatus.InProgress => trip.Status == TripStatus.Arrived,
                _ => false
            };

            if (!isValid)
                throw new InvalidOperation($"Cannot change status from {trip.Status} to {updateDto.Status}");

            trip.Status = (TripStatus)updateDto.Status;
            tripRepo.Update(trip);
            await _unitOfWork.SaveChangesAsync();

            var applicationUser = await FindApplicationUser<EndUser>(trip.EndUserId);

            await _tripHubService.UpdateTripStatusAsync(
                applicationUser.ApplicationUserId,
                updateDto.Status.ToString(),
                trip.Id);

            string messageKey = updateDto.Status switch
            {
                BookingStatus.Arrived => "DriverArrived_Content",
                BookingStatus.InProgress => "TripInProgress_Content",
                _ => "TripStatusUpdated_Content"
            };

            await _notificationService.SendNotificationAsync(new SendNotificationDTO
            {
                ReceiverId = trip.EndUserId,
                Title = "TripUpdated_Title",
                Content = messageKey,
                Type = updateDto.Status switch
                {
                    BookingStatus.Arrived => Shared.Enums.NotificationType.DriverArrived,
                    BookingStatus.InProgress => Shared.Enums.NotificationType.TripInProgress,
                    _ => Shared.Enums.NotificationType.TripStatusUpdated
                },
                TargetId = trip.Id.ToString()
            });
        }

        public async Task CancelTripAsync(int tripId, int userId, string? reason = null)
        {
            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();
            var trip = await tripRepo.GetByIdAsync(tripId);

            if (trip is null)
                throw new TripNotFound(tripId);

            if (trip.EndUserId != userId && trip.DriverId != userId)
                throw new InvalidOperation("Only the end user or assigned driver can cancel the trip.");

            bool canCancel = (trip.Status == TripStatus.Pending || trip.Status == TripStatus.Accepted) ||
                  (trip.TripType == (Domain.Enums.TripType)TripType.Walk && trip.Status == TripStatus.InProgress);

            if (!canCancel)
                throw new InvalidOperationException("Trip cannot be cancelled at this stage.");

            trip.Status = TripStatus.Cancelled;
            trip.CancellationReason = reason;

            tripRepo.Update(trip);
            await _unitOfWork.SaveChangesAsync();

            string receiverAppUserId = "";
            int receiverId = 0; 

            if (userId == trip.EndUserId) 
            {
                if (trip.DriverId.HasValue && trip.DriverId > 0)
                {
                    var driver = await FindApplicationUser<Driver>(trip.DriverId.Value);
                    receiverAppUserId = driver.ApplicationUserId;
                    receiverId = trip.DriverId.Value; 
                }
            }
            else 
            {
                var endUser = await FindApplicationUser<EndUser>(trip.EndUserId);
                receiverAppUserId = endUser.ApplicationUserId;
                receiverId = trip.EndUserId;
            }

            if (receiverId > 0 && !string.IsNullOrEmpty(receiverAppUserId))
            {
                await _tripHubService.UpdateTripStatusAsync(receiverAppUserId, trip.Status.ToString(), trip.Id);

                await _notificationService.SendNotificationAsync(new SendNotificationDTO
                {
                    ReceiverId = receiverId,
                    Title = "TripCancelled_Title",
                    Content = "Cancelled By Other Party",
                    Type = Shared.Enums.NotificationType.TripCancelled,
                    TargetId = trip.Id.ToString()
                });
            }
        }

        public async Task<IReadOnlyList<TripHistoryDTO>> GetUserTripHistoryAsync(int endUserId)
        {
            var endUserHistory = await HistoryDTOAsync(endUserId);
            return endUserHistory;
        }

        public async Task<IReadOnlyList<TripHistoryDTO>> GetDriverTripHistoryAsync(int driverId)
        {
            var driverHistory = await HistoryDTOAsync(null, driverId);
            return driverHistory;
        }

        public async Task FinishTripAsync(FinishTripDTO finishTripDTO)
        {
            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();
            var trip = await tripRepo.GetByIdAsync(finishTripDTO.TripId);

            if (trip is null)
                throw new TripNotFound(finishTripDTO.TripId);

            if (trip.TripType == Domain.Enums.TripType.Ride)
            {
                if (trip.DriverId != finishTripDTO.DriverId)
                    throw new InvalidOperation("Driver is not assigned to this trip.");
            }

            if (trip.Status != TripStatus.InProgress)
                throw new InvalidOperation("Only in-progress trips can be finished.");

            trip.Status = TripStatus.Completed;
            trip.FinishedAt = DateTime.UtcNow;
            trip.ActualPrice = finishTripDTO.ActualPrice;
            trip.DistanceInKm = finishTripDTO.DistanceInKm;
            trip.DurationInMinutes = finishTripDTO.DurationInMinutes;

            tripRepo.Update(trip);
            await _unitOfWork.SaveChangesAsync();

            var applicationUser = await FindApplicationUser<EndUser>(trip.EndUserId);

            await _tripHubService.UpdateTripStatusAsync(applicationUser.ApplicationUserId, trip.Status.ToString(), trip.Id);
            string notificationContent = trip.TripType == Domain.Enums.TripType.Walk
                                ? "Walking trip completed successfully."
                                : "Trip Completed. Check your receipt.";
            await _notificationService.SendNotificationAsync(new SendNotificationDTO
            {
                ReceiverId = trip.EndUserId,
                Title = "TripFinished_Title",
                Content = notificationContent,
                Type = Shared.Enums.NotificationType.TripCompleted,
                TargetId = trip.Id.ToString()
            });
        }

        public async Task RateTripAsync(RateTripDTO rateTripDTO)
        {
            var tripRepo = _unitOfWork.GetGenericRepository<Trip, int>();
            var trip = await tripRepo.GetByIdAsync(rateTripDTO.TripId);

            if (trip is null)
                throw new TripNotFound(rateTripDTO.TripId);

            if (trip.TripType == (Domain.Enums.TripType)TripType.Walk)
                throw new InvalidOperationException("This operation is not valid for walking trips.");

            if (trip.EndUserId != rateTripDTO.UserId)
                throw new InvalidOperation("Only the trip owner can rate it.");

            if (trip.Status != TripStatus.Completed)
                throw new InvalidOperation("You can only rate completed trips.");

            trip.Rating = rateTripDTO.Rating;
            trip.Comment = rateTripDTO.Comment;

            tripRepo.Update(trip);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<TripRequestDetailsDTO> GetTripDetailsAsync(int tripId)
        {
            var trip = await _unitOfWork.GetGenericRepository<Trip, int>().GetByIdAsync(tripId);
            if (trip is null) throw new TripNotFound(tripId);

            var endUser = await FindApplicationUser<EndUser>(trip.EndUserId);

            return new TripRequestDetailsDTO
            {
                TripId = trip.Id,
                PassengerName = endUser.FullName,
                MobilityMode = trip.MobilityMode.ToString(),
                PickupLocation = trip.PickupAddress,
                DropoffLocation = trip.DropoffAddress,
                DistanceInKm = trip.DistanceInKm ?? 0,
                DurationInMinutes = trip.DurationInMinutes ?? 0,
                EstimatedFare = trip.EstimatedPrice
            };
        }

        public async Task<IReadOnlyList<TripRequestDetailsDTO>> GetAvailableTripsAsync()
        {
            var spec = new AvailableTripsSpecification();

            var trips = await _unitOfWork.GetGenericRepository<Trip, int>().GetAllAsync(spec);


            return _mapper.Map<IReadOnlyList<TripRequestDetailsDTO>>(trips);
        }

        public async Task<int> GetCountOfTripsAsync()
        {
            var startOfToday = DateTime.Today;
            var endOfToday = startOfToday.AddDays(1).AddTicks(-1);
            return await _unitOfWork.GetGenericRepository<Trip, int>().CountAsync(t => t.CreatedAt >= startOfToday && t.CreatedAt <= endOfToday);
        }
        
        #region HelperMethod
        private async Task<IReadOnlyList<TripHistoryDTO>> HistoryDTOAsync(int? endUserId = null, int? driverId = null)
        {
            var spec = new TripHistorySpecification(endUserId, driverId);
            var trips = await _unitOfWork.GetGenericRepository<Trip, int>().GetAllAsync(spec);

            if (trips is not null && trips.Any())
                return _mapper.Map<IEnumerable<Trip>, IReadOnlyList<TripHistoryDTO>>(trips);

            return Array.Empty<TripHistoryDTO>();
        }

        private async Task<T> FindApplicationUser<T>(int entityId) where T : BaseEntity<int>, new()
        {
            var findApplicationUser = await _unitOfWork.GetGenericRepository<T, int>().GetByIdAsync(entityId);

            if (findApplicationUser is null)
                throw new UserNotFound(entityId);

            return findApplicationUser;
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var r = 6371;
            var dLat = (lat2 - lat1) * (Math.PI / 180);
            var dLon = (lon2 - lon1) * (Math.PI / 180);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * (Math.PI / 180)) * Math.Cos(lat2 * (Math.PI / 180)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return r * c;
        }

       
        #endregion
    }
}
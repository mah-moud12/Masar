using Masar.Shared.BookingModel;
using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ITripService
    {
        public Task<int> RequestTripAsync(CreateTripDTO createTripDTO);
        public Task AcceptTripAsync(int tripId,int driverId);
        public Task UpdateTripAsync(UpdateTripStatusDTO updateDto);
        public Task CancelTripAsync(int tripId,int userId, string? reason = null);
        public Task<IReadOnlyList<TripHistoryDTO>> GetUserTripHistoryAsync(int userId);
        public Task<IReadOnlyList<TripHistoryDTO>> GetDriverTripHistoryAsync(int driverId);
        public Task FinishTripAsync(FinishTripDTO finishTripDTO);
        public Task RateTripAsync(RateTripDTO rateTripDTO);
        public Task<TripRequestDetailsDTO> GetTripDetailsAsync(int tripId);
        public Task<IReadOnlyList<TripRequestDetailsDTO>> GetAvailableTripsAsync();
        public Task<int> GetCountOfTripsAsync();

    }
}

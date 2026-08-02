using Masar.Shared.Enums;

namespace Masar.Shared.BookingModel
{
    public class UpdateTripStatusDTO
    {
        public int TripId { get; set; }
        public int DriverId { get; set; }
        public BookingStatus Status { get; set; }

        public double? CurrentLat { get; set; }
        public double? CurrentLon { get; set; }
    }
}
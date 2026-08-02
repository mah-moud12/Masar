using Masar.Shared.Enums;

public class TripRequestDetailsDTO
{
    public int TripId { get; set; }
    public string PassengerName { get; set; } = default!;
    public string MobilityMode { get; set; }= default!;
    public string PickupLocation { get; set; } = default!;
    public string DropoffLocation { get; set; } = default!;
    public double DistanceInKm { get; set; }
    public int DurationInMinutes { get; set; }
    public decimal EstimatedFare { get; set; }
}
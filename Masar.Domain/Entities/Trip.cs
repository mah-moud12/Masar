using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
   
    public class Trip : BaseEntity<int>
    {
        public int EndUserId { get; set; }
        public EndUser? EndUser { get; set; }

        public int? DriverId { get; set; }
        public Driver? Driver { get; set; }
        public double Rating { get; set; }
        public string? Comment { get; set; } //  تعليق العميل بعد الرحلة
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public string PickupAddress { get; set; } = default!;

        public double DropoffLatitude { get; set; }
        public double DropoffLongitude { get; set; }
        public string DropoffAddress { get; set; } = default!;

        public decimal EstimatedPrice { get; set; }
        public decimal? ActualPrice { get; set; } 
        public double? DistanceInKm { get; set; } 
        public int? DurationInMinutes { get; set; }
       
        public TripStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AcceptedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        public string? CancellationReason { get; set; }

        public MobilityMode MobilityMode { get; set; }
        public TripType TripType { get; set; }
    }
}
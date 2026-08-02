using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.BookingModel
{
    public class CreateTripDTO
    {
        public int EndUserId { get; set; }
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public string PickupAddress { get; set; } = default!;
        public double DropoffLatitude { get; set; }
        public double DropoffLongitude { get; set; }
        public string DropoffAddress { get; set; } = default!;
        public decimal EstimatedPrice { get; set; }
        public MobilityMode MobilityMode { get; set; }
        public TripType TripType { get; set; }
    }
}

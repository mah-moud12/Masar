using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.BookingModel
{
    public class RateTripDTO
    {
        public int TripId { get; set; }
        public int UserId { get; set; } 
        public double Rating { get; set; }
        public string? Comment { get; set; }
    }
}

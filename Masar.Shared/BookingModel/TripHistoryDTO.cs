using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.BookingModel
{
    public class TripHistoryDTO
    {
        public int Id { get; set; }

        public string? PartnerName { get; set; }
        public string? PartnerImageUrl { get; set; } 
        public double Rating { get; set; }

        public string StartLocationName { get; set; } = default!;
        public string EndLocationName { get; set; } = default!;

        public string Fare { get; set; } = default!;

        public string TripTime { get; set; } = default!; // CreateAt
        public string DateLabel { get; set; } = default!;

        public string? Status { get; set; }
    }
}

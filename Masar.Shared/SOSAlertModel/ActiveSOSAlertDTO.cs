using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.SOSAlertModel
{
    public class ActiveSOSAlertDTO
    {
        public int Id { get; set; }
        public int EndUserId { get; set; }
        public string EndUserName { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; }
    }
}

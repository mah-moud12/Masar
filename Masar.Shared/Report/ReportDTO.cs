using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Report
{
    public class ReportDTO
    {
        public int Id { get; set; }  
        public SeverityLevel SeverityLevel { get; set; }
        public string Description { get; set; } = default!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public ReportStatus Status { get; set; }          
        public DateTime CreateAt { get; set; }         
        public DateTime UpdateAt { get; set; }          
        public int? AdminId { get; set; }
        public int EndUserId { get; set; }
    }
}

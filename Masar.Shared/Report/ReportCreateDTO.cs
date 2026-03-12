using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Report
{
    public class ReportCreateDTO
    {
        public SeverityLevel SeverityLevel { get; set; }  
        public string Description { get; set; } = default!;
        public double Latitude { get; set; }              // خط الطول
        public double Longitude { get; set; }             // دائرة العرض
        public int AdminId { get; set; }                 
        public int EndUserId { get; set; }
    }
}

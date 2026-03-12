using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.DriverModel
{
    public class DriverDTO
    {
        public string FullName { get; set; }= default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; }= default!;
        
        public string ModelCar { get; set; } = default!;
        public string LicensePlate { get; set; } = default!; // رقم العربية
        public int YearModel { get; set; }

        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Country { get; set; } = default!;
    }
}

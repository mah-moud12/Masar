using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.DriverModel
{
    public class UpdateVehicleDetailsDTO
    {
        public string ModelCar { get; set; } = default!;
        public string LicensePlate { get; set; } = default!;
        public int YearModel { get; set; }
        public VehicleType VehicleType { get; set; }

        public double Licences { get; set; }
        public int ExpireYear { get; set; }

        public string? PhotoCar { get; set; }
        public string? CarLicensePhoto { get; set; }
        public string? DriveLicensePhoto { get; set; }

        public string DrivingExperience { get; set; } = default!;

        public string PersonalPhoto { get; set; } = default!;
        public string DrugTestPhoto { get; set; } = default!;

    }
}

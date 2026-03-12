using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.DriverModel
{
    public class CreateDriverDTO
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string ModelCar { get; set; } = default!;
        public string LicensePlate { get; set; } = default!; // رقم العربية
        public int YearModel { get; set; }

        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Country { get; set; } = default!;


        public VehicleType VehicleType { get; set; }
        public double Licences { get; set; } = default!;// ده الرقم بتاع رخصة السواق 
        public int ExpireYear { get; set; } // سنة انتهاء رخصة  السواق
        public string DrivingExperience { get; set; } = default!;


        public string PhotoCar { get; set; } = default!;
        public string PersonalPhoto { get; set; } = default!;
        public string NationalId { get; set; } = default!;// رقم البطاقة الشخصية
        public string DrugTestPhoto { get; set; } = default!;
        public string CriminalRecord { get; set; } = default!;
        public string CarLicensePhoto { get; set; } = default!;
        public string DriveLicensePhoto { get; set; } = default!;
    }
}

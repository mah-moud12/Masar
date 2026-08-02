
using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Driver:User
    {
        // Id => Driver_Id
        public string? ModelCar { get; set; }
        public string? LicensePlate { get; set; }  // رقم العربية
        public float Rating { get; set; }
        public int YearModel { get; set; } = default!;
        public VehicleType VehicleType { get; set; } = default!;
        public string? DrivingExperience { get; set; } 


        public string? PhotoCar { get; set; } 
        public string? PersonalPhoto { get; set; } 
        public string? NationalId { get; set; }
        public string? DrugTestPhoto { get; set; }
        public int ExpireYear { get; set; } // سنة انتهاء رخصة السواق
        public double Licences { get; set; } = default!;// ده الرقم بتاع رخصة السواق 
        public string? CriminalRecord { get; set; } 
        public string? CarLicensePhoto { get; set; } 
        public string? DriveLicensePhoto { get; set; }

        #region Relationships

        #region Driver - EndUser
        public ICollection<Trip> EndUserRequests { get; set; } = new List<Trip>();
        #endregion
        #endregion

    }
}

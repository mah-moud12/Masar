using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class EndUser : User
    {
        //   => Accessibility profile
        public Vision_Level Vision_Level { get; set; }
        public SurfacePreference SurfacePreference { get; set; }
        public Hearing_Level Hearing_Level { get; set; }
        public MobilityMode MobilityMode { get; set; }
        public SlopeTolerance SlopeTolerance { get; set; }
        public LightingPreference LightingPreference { get; set; }

        #region Relationships
        #region EndUser - SOS_Alert
        public ICollection<SOS_Alert>? SOS_Alerts { get; set; }
        #endregion

        #region EndUser - Caregiver
        public ICollection<LiveShared>? Caregivers { get; set; }
        public ICollection<CaregiverInvite>? CaregiverInvites { get; set; }
        #endregion

        #region EndUser - Report
        public ICollection<Report>? Submit { get; set; }
        #endregion

        #region EndUser - EmergencyContact
        public ICollection<User_Emergancy> User_Emergancies { get; set; } = null!;
        #endregion


        #region EndUser - Driver

        public ICollection<Trip> DriverRequests { get; set; } = new List<Trip>();
        #endregion
        #endregion
    }
}

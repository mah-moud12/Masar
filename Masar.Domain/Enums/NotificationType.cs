using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Enums
{
    public enum NotificationType
    {
        CaregiverInviteReceived = 1,
        CaregiverInviteAccepted = 2,
        CaregiverInviteRejected = 3,

        TripRequestReceived = 4,
        TripAccepted = 5,
        DriverArrived = 6,
        TripStarted = 7,
        TripCancelled = 8,
        TripCompleted = 9,

        EmergencyAlert = 10,
        OffRouteAlert = 11, 
        SystemAnnouncement = 12,
        AccountUpdate = 13
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Enums
{
    public enum NotificationType
    {
        CaregiverInviteReceived = 1,  
        CaregiverInviteAccepted = 2,  
        CaregiverInviteRejected = 3,  

        TripAccepted = 5,             
        DriverArrived = 6,          
        TripCompleted = 7,  
        TripCancelled = 8,
        TripPenning = 9,
        TripStatusUpdated = 10,
        TripInProgress = 11,


        EmergencyAlert = 12,         
        OffRouteAlert = 13,          
        SOSAlert = 14,
        SystemAnnouncement = 15,      
        AccountUpdate = 16,
    }
}

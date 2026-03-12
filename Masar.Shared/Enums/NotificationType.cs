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

        TripRequestReceived = 4,
        TripAccepted = 5,             
        DriverArrived = 6,          
        TripStarted = 7,              
        TripCompleted = 8,   

        EmergencyAlert = 9,         
        OffRouteAlert = 10,          

        SystemAnnouncement = 11,      
        AccountUpdate = 12           
    }
}

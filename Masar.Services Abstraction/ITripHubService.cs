using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ITripHubService
    {
        public Task UpdateTripStatusAsync(string userId, string status, int tripId);
        public Task SendDriverLocationAsync(int tripId, double lat, double lng);

        public Task NotifyNewTripAsync(int tripId);

    }
}

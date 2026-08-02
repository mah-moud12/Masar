using Masar.Services_Abstraction;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using WebApplication1.Hubs;

namespace Masar.Services
{
    public class SOSHubService : ISOSHubService
    {
        private readonly IHubContext<SOSHub> _hubContext;

        public SOSHubService(IHubContext<SOSHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task AlertAdminsAsync(int sosId, int userId, string userName, decimal latitude, decimal longitude)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveAdminSOSAlert", new
            {
                sosId,
                userId,
                userName,
                latitude,
                longitude
            });
        }

        public async Task AlertCaregiverAsync(string caregiverAppUserId, int sosId)
        {
            await _hubContext.Clients.User(caregiverAppUserId).SendAsync("ReceiveCaregiverSOSAlert", new
            {
                sosId
            });
        }

        public async Task AcknowledgeAdminAlertAsync(int sosId)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("AdminSOSAcknowledged", new { sosId });
        }

        public async Task AcknowledgeUserAlertAsync(string userAppUserId, int sosId)
        {
            await _hubContext.Clients.User(userAppUserId).SendAsync("UserSOSAcknowledged", new { sosId });
        }

        public async Task AcknowledgeCaregiverAlertAsync(string caregiverAppUserId, int sosId)
        {
            await _hubContext.Clients.User(caregiverAppUserId).SendAsync("CaregiverSOSAcknowledged", new { sosId });
        }

        public async Task ResolveAdminAlertAsync(int sosId)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("AdminSOSResolved", new { sosId });
        }
        public async Task ResolveUserAlertAsync(string userId, int sosAlertId)
        {
            await _hubContext.Clients.User(userId).SendAsync("UserSOSResolved", new { sosId = sosAlertId });
        }

        public async Task ResolveCaregiverAlertAsync(string caregiverAppUserId, int sosId)
        {
            await _hubContext.Clients.User(caregiverAppUserId).SendAsync("CaregiverSOSResolved", new { sosId });
        }
    }
}
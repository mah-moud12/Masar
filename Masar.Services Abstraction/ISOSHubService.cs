using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ISOSHubService
    {
        Task AlertAdminsAsync(int sosId, int userId, string userName, decimal latitude, decimal longitude);
        Task AlertCaregiverAsync(string caregiverAppUserId, int sosId);

        Task AcknowledgeAdminAlertAsync(int sosId);
        Task AcknowledgeUserAlertAsync(string userAppUserId, int sosId);
        Task AcknowledgeCaregiverAlertAsync(string caregiverAppUserId, int sosId);

        Task ResolveUserAlertAsync(string userId, int sosAlertId);
        Task ResolveAdminAlertAsync(int sosId);
        Task ResolveCaregiverAlertAsync(string caregiverAppUserId, int sosId);
    }
}

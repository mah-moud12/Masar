using Microsoft.AspNetCore.SignalR;

namespace WebApplication1.Hubs
{
    public class SOSHub : Hub
    {
        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
        }

        public async Task JoinSOSGroup(int sosId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"SOS_{sosId}");
        }
    }
}

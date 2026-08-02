using Microsoft.AspNetCore.SignalR;

public class TripHub : Hub
{
    public async Task JoinTripGroup(int tripId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Trip_{tripId}");
    }
}
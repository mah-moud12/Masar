using Masar.Services_Abstraction;
using Microsoft.AspNetCore.SignalR;

public class TripHubService : ITripHubService
{
    private readonly IHubContext<TripHub> _hubContext;

    public TripHubService(IHubContext<TripHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task UpdateTripStatusAsync(string userId, string status, int tripId)
    {
        await _hubContext.Clients.User(userId).SendAsync("Status Updated", new { tripId, status });
    }

    public async Task SendDriverLocationAsync(int tripId, double lat, double lng)
    {
        await _hubContext.Clients.Group($"Trip_{tripId}").SendAsync("Driver Location Changed", new { lat, lng });
    }
    public async Task NotifyNewTripAsync(int tripId)
    {

        await _hubContext.Clients.Group("Drivers").SendAsync("NewTripAvailable", tripId);
    }
}
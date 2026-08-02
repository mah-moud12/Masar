using Microsoft.AspNetCore.Mvc;
using Masar.Services_Abstraction;
using Masar.Shared.BookingModel;
using Masar.Shared.Enums;

namespace Masar.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController : ControllerBase
    {
        private readonly ITripService _tripService;

        public TripsController(ITripService tripService)
        {
            _tripService = tripService;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestTrip([FromBody] CreateTripDTO createTripDTO)
        {
            var tripId = await _tripService.RequestTripAsync(createTripDTO);
            return Ok(new { TripId = tripId, Message = "Trip requested successfully." });
        }

        [HttpPost("accept/{tripId}/{driverId}")]
        public async Task<IActionResult> AcceptTrip(int tripId, int driverId)
        {
            await _tripService.AcceptTripAsync(tripId, driverId);
            return Ok(new { Message = "Trip accepted." });
        }

        [HttpPut("update-status")]
        public async Task<IActionResult> UpdateStatus(UpdateTripStatusDTO updateDto)
        {
            await _tripService.UpdateTripAsync(updateDto);
            return Ok(new { Message = $"Trip status updated to {updateDto.Status}." });
        }

        [HttpPost("finish")]
        public async Task<IActionResult> FinishTrip([FromBody] FinishTripDTO finishTripDTO)
        {
            await _tripService.FinishTripAsync(finishTripDTO);
            return Ok(new { Message = "Trip finished successfully." });
        }

        [HttpPost("cancel/{tripId}/{userId}")]
        public async Task<IActionResult> CancelTrip(int tripId, int userId, [FromQuery] string? reason)
        {
            await _tripService.CancelTripAsync(tripId, userId, reason);
            return Ok(new { Message = "Trip cancelled." });
        }

        [HttpPost("rate")]
        public async Task<IActionResult> RateTrip([FromBody] RateTripDTO rateTripDTO)
        {
            await _tripService.RateTripAsync(rateTripDTO);
            return Ok(new { Message = "Rating submitted." });
        }

        [HttpGet("history/user/{userId}")]
        public async Task<IActionResult> GetUserHistory(int userId)
        {
            var history = await _tripService.GetUserTripHistoryAsync(userId);
            return Ok(history);
        }

        [HttpGet("history/driver/{driverId}")]
        public async Task<IActionResult> GetDriverHistory(int driverId)
        {
            var history = await _tripService.GetDriverTripHistoryAsync(driverId);
            return Ok(history);
        }

        [HttpGet("{tripId}/details")]
        public async Task<IActionResult> GetTripDetails(int tripId)
        {
            var details = await _tripService.GetTripDetailsAsync(tripId);

            if (details == null)
                return NotFound(new { Message = "Trip details not found." });

            return Ok(details);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableTrips()
        {
            
            var trips = await _tripService.GetAvailableTripsAsync();
            return Ok(trips);
        }
    }
}
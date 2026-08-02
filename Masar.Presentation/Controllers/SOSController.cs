using Microsoft.AspNetCore.Mvc;
using Masar.Services_Abstraction;
using Masar.Shared.SOSAlertModel;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Masar.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SOSController : ControllerBase
    {
        private readonly ISOSService _sosService;

        public SOSController(ISOSService sosService)
        {
            _sosService = sosService;
        }

        [HttpPost("trigger")]
        public async Task<IActionResult> TriggerSOS([FromBody] CreateSOSRequestDTO request)
        {
            var alertId = await _sosService.TriggerSOSAsync(request);
            return Ok(new { Message = "SOS alert triggered successfully", AlertId = alertId });
        }

        [HttpPut("acknowledge/{id}")]
        public async Task<IActionResult> AcknowledgeSOS(int id)
        {
            await _sosService.AcknowledgeSOSAsync(id);
            return Ok(new { Message = "SOS alert acknowledged" });
        }

        [HttpPut("resolve")]
        public async Task<IActionResult> ResolveSOS([FromBody] ResolveSOSDTO resolveDto)
        {
            await _sosService.ResolveSOSAsync(resolveDto);
            return Ok(new { Message = "SOS alert resolved successfully" });
        }

        [HttpGet("active/admin")]
        public async Task<ActionResult<IReadOnlyList<ActiveSOSAlertDTO>>> GetAdminActiveAlerts()
        {
            var alerts = await _sosService.GetActiveAlertsAsync();
            return Ok(alerts);
        }

        [HttpGet("active/caregiver/{caregiverId}")]
        public async Task<ActionResult<IReadOnlyList<ActiveSOSAlertDTO>>> GetCaregiverActiveAlerts(int caregiverId)
        {
            var alerts = await _sosService.GetCaregiverActiveAlertsAsync(caregiverId);
            return Ok(alerts);
        }
    }
}
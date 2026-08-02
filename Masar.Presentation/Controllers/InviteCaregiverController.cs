using Masar.Services_Abstraction;
using Masar.Shared.Invite;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InviteCaregiverController : ControllerBase
    {
        private readonly ICaregiverInviteServices caregiverInviteServices;

        public InviteCaregiverController(ICaregiverInviteServices caregiverInviteServices)
        {
            this.caregiverInviteServices = caregiverInviteServices;
        }

        [HttpPost("send/{id}")]
        public async Task<ActionResult<bool>> SendInvite(int id, [FromBody] InviteCaregiverDTO inviteCaregiverDTO)
        {
            var invite = await caregiverInviteServices.SendInviteAsync(id, inviteCaregiverDTO);
            return Ok(invite);
        }

        [HttpPost("accept/{inviteId}")]
        public async Task<IActionResult> AcceptInvite(int inviteId)
        {
            await caregiverInviteServices.AcceptInviteAsync(inviteId);
            return Ok(new { message = "Invitation accepted successfully" });
        }

        [HttpPost("reject/{inviteId}")]
        public async Task<IActionResult> RejectInvite(int inviteId)
        {
            await caregiverInviteServices.RejectInviteAsync(inviteId);
            return Ok(new { message = "Invitation rejected" });
        }

        [HttpGet("pending/{caregiverId}")]
        public async Task<IActionResult> GetPendingInvites(int caregiverId)
        {
            var pendingInvites = await caregiverInviteServices.GetPendingInvitesAsync(caregiverId);
            return Ok(pendingInvites);
        }
    }
}
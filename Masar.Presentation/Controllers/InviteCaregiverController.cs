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
    public class InviteCaregiverController :ControllerBase
    {
        private readonly ICaregiverInviteServices caregiverInviteServices;

        public InviteCaregiverController(ICaregiverInviteServices caregiverInviteServices)
        {
            this.caregiverInviteServices = caregiverInviteServices;
        }
        [HttpPost]
        public async Task<ActionResult<bool>> SendInvite(int id , InviteCaregiverDTO inviteCaregiverDTO)
        {
            var invite = await caregiverInviteServices.SendInviteAsync(id, inviteCaregiverDTO);
            return Ok(invite);
        }
        [HttpPost]
        public async Task AcceptInvite(int inviteId)
        {
            await caregiverInviteServices.AcceptInviteAsync(inviteId);
        }

    }
}

using Masar.Shared.Invite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ICaregiverInviteServices
    {
        public Task<IEnumerable<GetCaregiverInviteDTO>> GetPendingInvitesAsync(int caregiverId);
        public Task<bool> SendInviteAsync(int EndUserId, InviteCaregiverDTO inviteCaregiver);
        public Task AcceptInviteAsync(int InviteId);
        public Task RejectInviteAsync(int InviteId);
    }
}

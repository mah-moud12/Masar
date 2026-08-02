using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Invite
{
    public class GetCaregiverInviteDTO
    {
        public int InviteId { get; set; }

        public string EndUserName { get; set; } = default!;

        public string Relation { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
    }
}

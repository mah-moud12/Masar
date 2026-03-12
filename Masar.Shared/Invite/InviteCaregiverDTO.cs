using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.Invite
{
    public class InviteCaregiverDTO
    {
        public string CaregiverName { get; set; } = default!;
        public string CaregiverEmail { get; set; } = default!;
        public string CaregiverPhone { get; set; } = default!;
        public CaregiverRelation CaregiverRelation { get; set; }
    }
}

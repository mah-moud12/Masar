using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class CaregiverInvite : BaseEntity<int>
    {

        public int EndUserId { get; set; }
        public EndUser EndUser { get; set; } = null!; // (EndUser) One -> Many (CaregiverInvite)
        [Required]
        public int CaregiverId { get; set; }
        public Caregiver Caregiver { get; set; } = null!;// (Caregiver One -> Many (CaregiverInvite)

        public CaregiverRelation Relation { get; set; }
        public InviteStatus Status { get; set; } = InviteStatus.Pending;

    }
}

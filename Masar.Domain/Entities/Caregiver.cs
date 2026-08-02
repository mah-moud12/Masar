using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Caregiver : User
    {
        #region Relationships
        #region Caregiver - SOS_Alert
        public ICollection<Base_Alert<Caregiver>> Resolve_Alerts { get; set; } = null!;
        #endregion


        #region Caregiver - EndUser
        public ICollection<LiveShared>? EndUsers { get; set; }
        public ICollection<CaregiverInvite>? CaregiverInvites { get; set; }
        #endregion
        #endregion
    }
}

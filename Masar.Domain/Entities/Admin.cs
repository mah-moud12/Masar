using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Admin : User
    {
        #region Relationships

        #region Admin - SOS_Alert
        public ICollection<Base_Alert<Admin>> Resolve_Alerts { get; set; } = null!;
        #endregion

        #region Admin - Report
        public ICollection<Report> Review { get; set; } = default!;
        #endregion 

        #endregion
    }
}

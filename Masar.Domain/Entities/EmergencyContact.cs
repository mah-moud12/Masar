
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class EmergencyContact : BaseEntity<int>
    {
        // Id => Contact_Id
        public bool IsPrimaryFlag { get; set; }
        public string Phone { get; set; } = default!;
        public string? Relation { get; set; }

        #region Relationships 

        #region EmergencyContact - EndUser
        public User_Emergancy? User_Emergancy { get; set; }
        #endregion

        #endregion
    }
}

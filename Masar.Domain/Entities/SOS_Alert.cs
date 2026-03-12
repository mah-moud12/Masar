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
    public class SOS_Alert : BaseEntity<int>
    {
        // Id => SOS_Id
        public DateTime CreateTime { get; set; }
        public decimal Longitude { get; set; }  // Location
        public decimal Latitude { get; set; } // Point
        public SOS_Status SOS_Status { get; set; }
        public int EndUser_Id { get; set; }

        #region Relations

        #region SOS - EndUser
        public EndUser EndUser { get; set; } = default!;
        #endregion

        #region SOS - Admin_Alert
        public Admin_Alert? Admin_Alert { get; set; } 

        #endregion
        #region SOS - Cav_Alert
        public Caregiver_Alert? Cav_Alert { get; set; } 
        #endregion

        #endregion
    }
}

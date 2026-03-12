using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class User_Emergancy
    {
        public int EndUser_Id { get; set; }
        public EndUser EndUser { get; set; } = null!;

        [Key]
        public int Emerg_Id { get; set; }
        public EmergencyContact EmergencyContact { get; set; } = null!;
    }
}

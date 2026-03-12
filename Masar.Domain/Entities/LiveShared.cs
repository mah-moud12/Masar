using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using Masar.Domain.Enums;


namespace Masar.Domain.Entities
{
    //[PrimaryKey(nameof(EndUser_Id), nameof(Cav_Id))]
    public class LiveShared
    {
        public int EndUser_Id { get; set; }
        public EndUser EndUser { get; set; } = null!;
        public CaregiverRelation Relation { get; set; }
        public int Cav_Id { get; set; }
        public Caregiver Caregiver { get; set; } = null!;
    }
}

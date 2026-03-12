using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
   
    public class Driver_EndUser
    {
        public int EndUser_Id { get; set; }
        public EndUser? EndUser { get; set; }

        public int Driver_Id { get; set; }
        public Driver? Driver { get; set; }

    }
}
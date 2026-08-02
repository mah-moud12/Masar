using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.SOSAlertModel
{
    public class ResolveSOSDTO
    {
        public int SOSAlertId { get; set; }
        public int ResolverId { get; set; } //  CaregiverId or AdminId  
        public string ResolverType { get; set; } = null!; // "Admin" or "Caregiver"
    }
}

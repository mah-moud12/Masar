using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities.Idenity
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = default!;
        public virtual ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();
        public DateTime? LastActivityDate { get; set; }
    }
}

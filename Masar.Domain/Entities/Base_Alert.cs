using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Base_Alert<T> where T : BaseEntity<int> 
    {
        public int Resolver_Id { get; set; }
        public T Resolve { get; set; } = null!;
        [Key]
        public int SOS_Alert_Id { get; set; }
        public SOS_Alert SOS_Alert { get; set; } = null!;
    }
}

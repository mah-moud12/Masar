using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.Specifications
{
    internal class EndUserWithDriverSpecification:BaseSpacification<EndUser,int>
    {
        public EndUserWithDriverSpecification():base(null)
        {
            AddIncludeExp(u=> u.Driver_EndUser!.Driver!);
        }
        public EndUserWithDriverSpecification(int id):base(u=>u.Id == id)
        {
            AddIncludeExp(u=> u.Driver_EndUser!.Driver!);
        }
    }
}

using Masar.Shared.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ICaregiverServices
    {
        public Task<IEnumerable<UserDTO>> GetAllIUserByCaregiverId(int caregiverId);
    }
}

using Masar.Shared.DriverModel;
using Masar.Shared.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface IAuthenticationService
    {
        public Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO);
        public Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO);
        public Task<bool> SubmitDriverRequestAsync(CreateDriverDTO createDTO);

    }
}

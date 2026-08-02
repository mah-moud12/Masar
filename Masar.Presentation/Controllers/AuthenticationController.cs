using Masar.Shared.DriverModel;
using Masar.Shared.IdentityDTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly Masar.Services_Abstraction.IAuthenticationService _authentication;

        public AuthenticationController(Masar.Services_Abstraction.IAuthenticationService authentication)
        {
            _authentication = authentication;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<AuthResponseDTO>> Login(LoginDTO loginDTO)
        {
            var authResponseDTO = await _authentication.LoginAsync(loginDTO);
            return Ok(authResponseDTO);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<AuthResponseDTO>> Register(RegisterDTO register)
        {
            var authResponseDTO = await _authentication.RegisterAsync(register);
            return Ok(authResponseDTO);
        }

        [HttpPost("SubmitDriverRequest")]
        public async Task<ActionResult<bool>> SubmitDriverRequest(CreateDriverDTO createDTO)
        {
            var result = await _authentication.SubmitDriverRequestAsync(createDTO);
            return Ok(result);
        }
    }
}
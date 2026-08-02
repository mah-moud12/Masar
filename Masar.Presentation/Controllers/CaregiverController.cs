using Masar.Services_Abstraction;
using Masar.Shared.UserModel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaregiverController : ControllerBase
    {
        private readonly ICaregiverServices _caregiverServices;

        public CaregiverController(ICaregiverServices caregiverServices)
        {
            _caregiverServices = caregiverServices;
        }

        [HttpGet("users/{caregiverId}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUsers(int caregiverId)
        {
            var users = await _caregiverServices.GetAllIUserByCaregiverId(caregiverId);

            return Ok(users);
        }
    }
}
using Masar.Presentation.Attributes;
using Masar.Services_Abstraction;
using Masar.Shared;
using Masar.Shared.Invite;
using Masar.Shared.UserModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;
        //private readonly ICaregiverInviteServices _inviteService;
        //, ICaregiverInviteServices caregiverInviteServices
        public UserController(IUserServices userServices)
        {
            _userServices = userServices;
            //_inviteService = caregiverInviteServices;
        }

        [HttpGet]
        [Authorize]
        //[RedisAtrribute]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUser([FromQuery] EndUserQueryParams queryParams)
        {
            var users = await _userServices.GetAllUserAsync(queryParams);
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetUser(int id)
        {
           
            var user = await _userServices.GetUserDetailsAsync(id);
            return Ok(user);
        }
        [HttpPost]
        public async Task<ActionResult<bool>> AddUser(CreateEndUserDTO createDTO)
        {
            var userAdd = await _userServices.AddUserAsync(createDTO);
            return Ok(userAdd);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateUser(int id, UserUpdateViewModelDTO userUpdateView)
        {
            var userUpdate = await _userServices.UpdateUser(id, userUpdateView);
            return Ok(userUpdate);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteUser(int id)
        {
            var userDelete = await _userServices.DeleteUserAsync(id);
            return Ok(userDelete);
        }
        //[HttpPost("invite-caregiver")]
        //public async Task<IActionResult> SendInvite([FromBody] InviteCaregiverDTO dto,int userId)
        //{
        //    var send = await _inviteService.SendInviteAsync(userId, dto);
        //    return Ok(send);
        //}

    }
}

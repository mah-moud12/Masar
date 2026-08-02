using Masar.Shared;
using Masar.Shared.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface IUserServices
    {
        public Task<IEnumerable<UserDTO>> GetAllUserAsync(EndUserQueryParams queryParams);
        public Task<UserDTO?> GetUserDetailsAsync(int id);
        public Task<bool> AddUserAsync(CreateEndUserDTO createDTO);
        public Task<bool> UpdateUser(int id, UserUpdateViewModelDTO userUpdateView);
        public Task<UserUpdateViewModelDTO?> GetUserTOUpdate(int id);
        public Task<bool> DeleteUserAsync(int id);
        public Task<int> GetCountOfEndUsers();
    }
}

using Masar.Shared.Enums;
using Masar.Shared.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.CaregiverModel
{
    public record CaregiverDTO
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string Password { get; set; } = default!;
        // CreateAt => RegisterDate
        public string Phone { get; set; } = default!;
        public string Address { get; set; } = default!;
        public AccountStatus AccountStatus { get; set; }
        public string UserName { get; set; } = default!;
        public string UserEmail { get; set; } = default!;

    }
}

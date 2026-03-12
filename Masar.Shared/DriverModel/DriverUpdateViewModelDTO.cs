using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.DriverModel
{
    public class DriverUpdateViewModelDTO
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string PersonalPhoto { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Password { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
    }
}

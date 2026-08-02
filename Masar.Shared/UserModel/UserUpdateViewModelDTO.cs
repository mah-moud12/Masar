using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared.UserModel
{
    public class UserUpdateViewModelDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!; // 
        public string Email { get; set; } = default!; // 
        public string Phone { get; set; } = default!; // 
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public AccountStatus AccountStatus { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string EmergancyContact { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string Role { get; set; } = default!;

        public Vision_Level Vision_Level { get; set; }
        public SurfacePreference SurfacePreference { get; set; }
        public Hearing_Level Hearing_Level { get; set; }
        public MobilityMode MobilityMode { get; set; }
        public SlopeTolerance SlopeTolerance { get; set; }
        public LightingPreference LightingPreference { get; set; }
    }
}

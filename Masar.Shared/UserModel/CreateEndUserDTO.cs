using Masar.Shared.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace Masar.Shared.UserModel
{
    public class CreateEndUserDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Name is too long")]
        public string FullName { get; set; } = default!;

        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "Street address is required")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = default!;

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBarth { get; set; }

        // Accessibility Preferences
        [Required(ErrorMessage = "Please select Vision Level")]
        public Vision_Level Vision_Level { get; set; }

        [Required(ErrorMessage = "Please select Surface Preference")]
        public SurfacePreference SurfacePreference { get; set; }

        [Required(ErrorMessage = "Please select Hearing Level")]
        public Hearing_Level Hearing_Level { get; set; }

        [Required(ErrorMessage = "Please select Mobility Mode")]
        public MobilityMode MobilityMode { get; set; }

        [Required(ErrorMessage = "Please select Slope Tolerance")]
        public SlopeTolerance SlopeTolerance { get; set; }

        [Required(ErrorMessage = "Please select Lighting Preference")]
        public LightingPreference LightingPreference { get; set; }
    }
}
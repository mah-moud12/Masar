using Masar.Shared.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Masar.Shared.IdentityDTOs
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = default!;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Street is required.")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; } = default!;

        [Required(ErrorMessage = "Date of birth is required.")]
        public DateTime DateOfBirth { get; set; }
        public TypeOfUser TypeOfUser { get; set; }

    }
}
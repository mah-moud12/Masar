using Masar.Shared.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Masar.Shared.DTOs
{
    public class DriverRequestDTO
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = default!;

        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, MinLength(6)]
        public string Password { get; set; } = default!;

        [Required, Phone]
        public string Phone { get; set; } = default!;

        [Required]
        public string Street { get; set; } = default!;

        [Required]
        public string City { get; set; } = default!;

        [Required]
        public string Country { get; set; } = default!;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DriverRequestStatus Status { get; set; }





        public string? ModelCar { get; set; }

        public string? LicensePlate { get; set; }

        public int YearModel { get; set; }

        public VehicleType VehicleType { get; set; }

        public double Licences { get; set; }

        public int ExpireYear { get; set; }

        public string DrivingExperience { get; set; } = default!;

        public float Rating { get; set; }

        public string PersonalPhoto { get; set; } = default!;

        public string? PhotoCar { get; set; }

        public string? CarLicensePhoto { get; set; }

        public string? DriveLicensePhoto { get; set; }

        public string DrugTestPhoto { get; set; } = default!;

        public string? NationalId { get; set; }

        public string? CriminalRecord { get; set; }
    }
}
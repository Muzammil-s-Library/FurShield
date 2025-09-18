using FurShield.Models;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace FurShield.Data
{
    public class ApplicationUser : IdentityUser
    {
        // Common
        public string FullName { get; set; }

        // ✅ Replaced Address with Lat/Lng
        public string? Address { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }

        // Veterinarian-specific
        public string? Specialization { get; set; }
        public string? Avaliable { get; set; }
        public int? ExperienceYears { get; set; }

        // ✅ Separate availability ranges
        public string? MorningFrom { get; set; }
        public string? MorningTo { get; set; }
        public string? AfternoonFrom { get; set; }
        public string? AfternoonTo { get; set; }
        public string? EveningFrom { get; set; }
        public string? EveningTo { get; set; }

        // Shelter-specific
        public string? ShelterName { get; set; }
        public string? ContactPersonName { get; set; }

        // Optional: for quick role lookup
        public string? UserRole { get; set; }

        public string? ProfileImagePath { get; set; }

        public virtual ICollection<DoctorReview> DoctorReviews { get; set; } = new List<DoctorReview>();
    }
}

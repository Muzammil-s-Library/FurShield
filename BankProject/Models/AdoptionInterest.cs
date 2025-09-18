using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class AdoptionInterest
    {
        public int Id { get; set; }

        [Required]
        public int AdoptablePetId { get; set; }

        [Required]
        [EmailAddress]
        public string AdopterEmail { get; set; } = string.Empty;

        [Required]
        public string AdopterName { get; set; } = string.Empty;

        [Required]
        public string AdopterPhone { get; set; } = string.Empty;

        public string? Message { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public string? ShelterResponse { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public DateTime? ResponseDate { get; set; }

        // Navigation properties
        public virtual AdoptablePet AdoptablePet { get; set; } = null!;
    }

    public enum AdoptionStatus
    {
        Pending,
        Approved,
        Rejected,
        Completed
    }
}

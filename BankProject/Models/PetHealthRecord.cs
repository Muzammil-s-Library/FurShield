using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class PetHealthRecord
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }
        public Pet Pet { get; set; } = null!;

        // From old PetHealthRecord
        public string? Vaccination { get; set; }
        public DateTime? VaccinationDate { get; set; }
        public string? Allergy { get; set; }
        public string? Illness { get; set; }
        public string? Treatment { get; set; }
        public DateTime? TreatmentDate { get; set; }

        // From HealthRecord
        [Required]
        public string RecordType { get; set; } = string.Empty; // Vaccination, Illness, Treatment, etc.

        [Required]
        public DateTime RecordDate { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? VeterinarianName { get; set; }
        public string? DocumentUrl { get; set; }

        // Common
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

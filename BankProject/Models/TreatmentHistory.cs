using FurShield.Data;
using FurShield.Models;
using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class TreatmentHistory
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }
        public Pet Pet { get; set; } = null!;


        public string? VeterinarianId { get; set; } = string.Empty;
        public virtual ApplicationUser Veterinarian { get; set; } = null!;


        public DateTime TreatmentDate { get; set; }


        public string Symptoms { get; set; } = string.Empty;


        public string Diagnosis { get; set; } = string.Empty;

        public string? PrescribedMedication { get; set; }
        public string? FollowUpActions { get; set; }
        public List<TreatmentLabResult> LabResults { get; set; } = new();

        // From old TreatmentHistory

        public string TreatmentName { get; set; } = string.Empty;


        public string VetName { get; set; } = string.Empty;

        // Common
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

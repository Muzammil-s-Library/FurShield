using FurShield.Models;
using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class PetCareLog
    {
        public int Id { get; set; }

        [Required]
        public int AdoptablePetId { get; set; }

        [Required]
        public string CareType { get; set; } = string.Empty; // Feeding, Grooming, Medical

        [Required]
        public DateTime CareDate { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public string? CaregiverName { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual AdoptablePet AdoptablePet { get; set; } = null!;
    }

    public enum CareType
    {
        Feeding,
        Grooming,
        Medical,
        Exercise,
        Socialization
    }
}

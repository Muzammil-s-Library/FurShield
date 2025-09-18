using FurShield.Data;
using FurShield.Models;
using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class AdoptablePet
    {
        public int Id { get; set; }

        [Required]
        public string ShelterId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Species { get; set; } = string.Empty;

        [Required]
        public string Breed { get; set; } = string.Empty;

        [Required]
        [Range(0, 30)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string HealthStatus { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAdopted { get; set; } = false;

        public DateTime ListedDate { get; set; } = DateTime.Now;

        public DateTime? AdoptedDate { get; set; }

        public string? AdopterEmail { get; set; }

        // Navigation properties
        public virtual ApplicationUser Shelter { get; set; } = null!;
        public virtual ICollection<PetCareLog> CareLog { get; set; } = new List<PetCareLog>();
        public virtual ICollection<AdoptionInterest> AdoptionInterests { get; set; } = new List<AdoptionInterest>();
        public virtual ICollection<PetComment> Comments { get; set; } = new List<PetComment>();

    }
}

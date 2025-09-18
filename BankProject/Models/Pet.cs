using FurShield.Data;
using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class Pet
    {
        [Key]
        public int PetId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Pet Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Species")]
        public string Species { get; set; }

        [Required]
        [Display(Name = "Breed")]
        public string Breed { get; set; }

        [Range(0, 50)]
        [Display(Name = "Age (Years)")]
        public int Age { get; set; }

        [Display(Name = "Medical History")]
        public string MedicalHistory { get; set; }

        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; }

        [Display(Name = "Gender")]
        public string? Gender { get; set; }





        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public ICollection<PetImage> PetImages { get; set; }
        public ICollection<Vaccination> Vaccinations { get; set; }
        public ICollection<Allergy> Allergies { get; set; }
        public ICollection<Illness> Illnesses { get; set; }
        public ICollection<TreatmentHistory> TreatmentHistories { get; set; }
        public ICollection<PetDocument> PetDocuments { get; set; }
        public ICollection<PetInsurance> PetInsurances { get; set; }
        public ICollection<PetHealthRecord> HealthRecords { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class Allergy
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public Pet Pet { get; set; }

        [Required]
        public string AllergyType { get; set; }

        public string Details { get; set; }
        public string Severity { get; set; }
    }
}

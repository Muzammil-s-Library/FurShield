using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class PetImage
    {
        [Key]
        public int PetImageId { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        // Foreign Key
        public int PetId { get; set; }
        public Pet Pet { get; set; }
    }
}

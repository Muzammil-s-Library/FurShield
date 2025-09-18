using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class Vaccination
    {
        public int Id { get; set; }
        public int PetId { get; set; }  // Foreign key
        public Pet Pet { get; set; }

        [Required]
        public string VaccineName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateGiven { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NextDueDate { get; set; }

        public string VetName { get; set; }
    }
}

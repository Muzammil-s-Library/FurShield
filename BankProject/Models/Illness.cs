using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class Illness
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public Pet Pet { get; set; }

        [Required]
        public string IllnessName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DiagnosedOn { get; set; }

        public string Status { get; set; }  // Recovered, Ongoing
        public string Notes { get; set; }
    }
}

using FurShield.Data;
using FurShield.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurShield.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to Veterinarian
        [Required]
        public string VeterinarianId { get; set; } // if using IdentityUser
        [ForeignKey("VeterinarianId")]
        public ApplicationUser Veterinarian { get; set; }

        // Foreign Key to User (Pet Owner)
        [Required]
        public string UserId { get; set; }  // IdentityUser Id
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        // Foreign Key to Pet
        [Required]
        public int PetId { get; set; }
        [ForeignKey("PetId")]
        public Pet Pet { get; set; } // Pet model

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan AppointmentTime { get; set; }

        [StringLength(200)]
        public string Reason { get; set; }  // Optional description
        public string IsConfirmed { get; set; } = "Pending";

    }
}

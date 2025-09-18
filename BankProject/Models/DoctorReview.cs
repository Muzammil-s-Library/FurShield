using System.ComponentModel.DataAnnotations;
using FurShield.Data;

namespace FurShield.Models
{
    public class DoctorReview
    {
        public int Id { get; set; }

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ReviewerName { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(300)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ApplicationUser Doctor { get; set; } = null!;
    }
}

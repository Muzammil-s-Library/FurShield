using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class PetComment
    {
        public int Id { get; set; }

        [Required]
        public int AdoptablePetId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // 1–5 stars

        [Required]
        [StringLength(200)]
        public string CommentText { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public virtual AdoptablePet AdoptablePet { get; set; } = null!;
    }
}

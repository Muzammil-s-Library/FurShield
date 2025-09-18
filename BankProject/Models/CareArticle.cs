using FurShield.Data;
using System.ComponentModel.DataAnnotations;

namespace FurShield.Models
{
    public class CareArticle
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty; // Feeding, Hygiene, Exercise, Health, Training

        public string? ImageUrl { get; set; }

        public string? VideoUrl { get; set; }

        [StringLength(500)]
        public string? Summary { get; set; }

        public string? Tags { get; set; }

        public bool IsPublished { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public string? AuthorId { get; set; }

        // Navigation properties
        public virtual ApplicationUser? Author { get; set; }
    }

    public enum CareCategory
    {
        Feeding,
        Hygiene,
        Exercise,
        Health,
        Training,
        Grooming,
        Safety,
        Behavior
    }
}

using FurShield.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurShield.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; } // Food, Grooming, Toys

        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }
        public int Stock { get; set; }

        // ✅ Link product to the user who created it
        [Required]
        public string UserId { get; set; }

    
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GamerVault.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }  // Optional description

        [Required]
        public string Category { get; set; } = string.Empty; // e.g., "Game", "Console"

        [Column(TypeName = "decimal(18,2)")] // Ensures proper currency format
        [Required]
        public decimal Price { get; set; }

        //public int Stock { get; set; }  // Tracks inventory

       // public string? ImageUrl { get; set; }  // Optional: Store product image paths
    }
}

// Models/Product.cs
using System.ComponentModel.DataAnnotations;

namespace EcommerceDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty; // Initialize with default
        
        public string? Description { get; set; } // Make nullable
        
        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }
        
        public string? ImageUrl { get; set; } // Make nullable!
        
        public int StockQuantity { get; set; } = 0;
    }
}
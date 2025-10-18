using System.ComponentModel.DataAnnotations;

namespace VNEShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public required string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }

        public string? Category { get; set; }

        public List<string> Sizes { get; set; } = new List<string>();
    }
}

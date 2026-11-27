
using System.ComponentModel.DataAnnotations;

namespace ProductAPI.DTOs
{
    public class ProductUpdateDto
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 10000000,
            ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [StringLength(500,
            ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0, 1000000,
            ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }
    }
}

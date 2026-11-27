using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;

namespace ProductAPI.DTOs
{
    public class ProductWriteDto
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be 2 and 100 characters.")]
        public string Name { get; set; } = "";

        [Required]
        [Range(0.01, 100000000,
        ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [StringLength(1000,
        ErrorMessage = "Description is not above to 1000 characters.")]
        public string Description { get; set; } = "";

        [Required]
        [Range(0, 100000,
        ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }
    }
}
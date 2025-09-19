using System.ComponentModel.DataAnnotations;

namespace CarWorld.Blazor.Models
{
    public class CarDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public string Status { get; set; } = "Available";
    }
}

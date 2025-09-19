using System.ComponentModel.DataAnnotations;

namespace CarWorld.DTO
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
        [FutureDate(ErrorMessage = "Due date must be in the future")]
        public DateTime DueDate { get; set; }

        public string Status { get; set; } = "Available";
    }

    // Custom validation attribute for DueDate
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dt) return dt > DateTime.Now;
            return false;
        }
    }
}

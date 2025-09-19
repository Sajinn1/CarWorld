using CarWorld.Models.Abstract;
using System.ComponentModel.DataAnnotations;

namespace CarWorld.Data.Entities
{
    public class CarItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;    
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Available";
    }
}

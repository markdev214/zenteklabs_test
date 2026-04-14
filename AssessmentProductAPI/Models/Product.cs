using System.ComponentModel.DataAnnotations;

namespace AssessmentProductAPI.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        [MaxLength(500)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Colour { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}

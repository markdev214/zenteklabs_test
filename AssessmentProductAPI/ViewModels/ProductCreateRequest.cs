using System.ComponentModel.DataAnnotations;

namespace AssessmentProductAPI.ViewModels
{
    public class ProductCreateRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Colour { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AssessmentProductAPI.Models
{
    public class AppUser
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Password { get; set; } = string.Empty;
    }
}

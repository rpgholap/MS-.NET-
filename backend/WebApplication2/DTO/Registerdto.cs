using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.DTO
{
    public class Registerdto
    {
        
            [Required]
            [StringLength(50, MinimumLength = 3)]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [StringLength(100, MinimumLength = 6)]
            public string Password { get; set; }

            [Required]
            public UserRole Role { get; set; }
        
    }
}

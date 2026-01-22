using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTO
{
    public class Logindto
    {
       
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public string Password { get; set; }
        
    }
}

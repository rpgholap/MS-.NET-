using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.DTO
{
    public class DistributeRationDto
    {
        [Required]
        [StringLength(12)]
        public string CardNumber { get; set; }

        [Required]
        public List<GrainType> Grains { get; set; }

        [Required]
        public string Otp { get; set; }
    }
}

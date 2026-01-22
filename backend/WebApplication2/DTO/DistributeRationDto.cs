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
        public GrainType Grain { get; set; }
    }
}

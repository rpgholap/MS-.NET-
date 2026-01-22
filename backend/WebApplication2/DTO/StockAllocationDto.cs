using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication1.DTO
{
    public class StockAllocationCreateDto
    {
        [Required]
        public int ShopId { get; set; }

        [Required]
        public string MonthYear { get; set; }

        [Required]
        public GrainType Grain { get; set; }

        [Required]
        [Range(1, 100000)]
        public decimal QuantityAllocated { get; set; }

        [Required]
        [EmailAddress]
        public string AdminEmail { get; set; }

        [Required]
        public string AdminPassword { get; set; }
    }
}

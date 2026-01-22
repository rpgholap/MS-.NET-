using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.Models
{
    public class MonthlyEntitlement
    {
        [Key]
        public int EntitlementId { get; set; }

        [Required]
        public GrainType grain { get; set; }

        [Required, Range(100, 500)]
        public decimal QuantityPerPerson { get; set; }
    }
}

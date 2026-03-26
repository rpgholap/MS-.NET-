using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.DTO
{
    public class MonthlyEntitlementdto
    {
        public GrainType grain { get; set; }

        [Required, Range(0.1, 100.0)]
        public decimal QuantityPerPerson { get; set; }
    }
}

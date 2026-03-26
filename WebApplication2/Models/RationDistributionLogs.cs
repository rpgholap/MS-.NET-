using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication2.Enums;
using WebApplication2.Models;

namespace WebApplication2.Models
{
    public class RationDistributionLogs
    {
        [Key]
        public int DistributionId { get; set; }

        [Required]
        [ForeignKey("RationCard")]
        public string CardNumber { get; set; }

        public RationCard RationCard { get; set; }

        [Required]
        [ForeignKey("Shop")]
        public int ShopId { get; set; }

        public RationShop Shop { get; set; }

        [Required]
        public GrainType grain { get; set; }

        [Required]
        public decimal QuantityGiven { get; set; }

        [Required]
        public string DistributionMonth { get; set; }

        public DateTime DistributionDate { get; set; } = DateTime.Now;

        [Required]
        public DistributionStatus Status { get; set; }
    }
}

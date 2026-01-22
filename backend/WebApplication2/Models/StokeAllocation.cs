namespace WebApplication2.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using WebApplication2.Enums;

    public class StockAllocation
    {
        [Key]
        public int AllocationId { get; set; }

        [Required]
        [ForeignKey("Shop")]
        public int ShopId { get; set; }

        public RationShop Shop { get; set; }

        [Required]
        public string MonthYear { get; set; }

        [Required]
        public GrainType grain { get; set; }

        [Required, Range(1, 100000)]
        public decimal QuantityAllocated { get; set; }

        [Required]
        [ForeignKey("Admin")]
        public int AllocatedBy { get; set; }

        public User Admin { get; set; }

        [Required]
        public AllocationStatus Status { get; set; }

        public DateTime AllocatedDate { get; set; } = DateTime.Now;
    }
}


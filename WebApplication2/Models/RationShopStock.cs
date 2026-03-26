namespace WebApplication2.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using WebApplication2.Enums;


    public class RationShopStock
    {
        [Key]
        public int StockId { get; set; }

        [Required]
        [ForeignKey("Shop")]
        public int ShopId { get; set; }

        public RationShop Shop { get; set; }

        [Required]
        public GrainType grain { get; set; }

        [Required]
        public decimal AvailableStock { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

}
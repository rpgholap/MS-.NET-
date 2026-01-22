namespace WebApplication2.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using WebApplication2.Enums;

    public class RationShop
    {
        [Key]
        public int ShopId { get; set; }

        [Required, StringLength(150)]
        public string ShopName { get; set; }

        [Required]
        [StringLength(500)]
        public string Location { get; set; }

        [Required]
        [ForeignKey("Shopkeeper")]
        public int ShopkeeperId { get; set; }

        public User Shopkeeper { get; set; }

        [Required]
        public ShopStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}

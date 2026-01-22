using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTO
{
    public class GetShopApprovaldto
    {
        [Required]
        [StringLength(150)]
        public string ShopName { get; set; }

        [Required]
        [StringLength(500)]
        public string Location { get; set; }
    }
}

namespace WebApplication2.Models
{
    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    using WebApplication2.Enums;


    public class RationCard
    {
        [Key]
        [Required]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "Card number must be exactly 12 characters")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Citizen email is required")]
        [EmailAddress]
        [StringLength(100)]
        public string CitizenEmail { get; set; }

        [ForeignKey("CitizenEmail")]
        public User Citizen { get; set; }

        [Required, StringLength(100)]
        public string HeadOfFamilyName { get; set; }

        [Required, Range(1, 20)]
        public int FamilyMemberCount { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }

        [Required]
        [ForeignKey("Shop")]
        public int ShopId { get; set; }

        public RationShop Shop { get; set; }

        [Required]
        public RationCardStatus Status { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;
    }

}

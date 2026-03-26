using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTO
{
    public class UpdateCitizendto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string HeadOfFamilyName { get; set; }

        [Required]
        [Range(1, 20)]
        public int FamilyMemberCount { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string Address { get; set; }
    }
}

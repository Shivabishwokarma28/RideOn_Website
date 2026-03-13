using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideOn_API.Models
{
    public class LoyaltyPoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public int Points { get; set; }

        public DateTime EarnedDate { get; set; } = DateTime.UtcNow;
    }
}

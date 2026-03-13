using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideOn_API.Models
{
    public class Driver
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public string LicenseNumber { get; set; } = string.Empty;

        public VehicleType Vehicle { get; set; }

        public bool IsOnline { get; set; } = false;

        public double Rating { get; set; } = 5.0;
    }
}

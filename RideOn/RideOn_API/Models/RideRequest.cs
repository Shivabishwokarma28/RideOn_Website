using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideOn_API.Models
{
    public class RideRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public int? DriverId { get; set; }

        [ForeignKey("DriverId")]
        public Driver? Driver { get; set; }

        [Required]
        public string Origin { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;

        public VehicleType VehicleType { get; set; }

        public PricingMode PricingMode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProposedPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? FinalPrice { get; set; }

        public RideStatus Status { get; set; } = RideStatus.Pending;

        public bool RouteDeviationAlertSent { get; set; } = false;

        public bool EmergencyAlertTriggered { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

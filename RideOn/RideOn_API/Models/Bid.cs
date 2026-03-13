using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideOn_API.Models
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RideRequestId { get; set; }

        [ForeignKey("RideRequestId")]
        public RideRequest? RideRequest { get; set; }

        [Required]
        public int DriverId { get; set; }

        [ForeignKey("DriverId")]
        public Driver? Driver { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BidPrice { get; set; }

        public BidStatus Status { get; set; } = BidStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

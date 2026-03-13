using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideOn_API.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RideRequestId { get; set; }

        [ForeignKey("RideRequestId")]
        public RideRequest? RideRequest { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Status { get; set; } = "Pending";

        public string PaymentMethod { get; set; } = "Cash";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

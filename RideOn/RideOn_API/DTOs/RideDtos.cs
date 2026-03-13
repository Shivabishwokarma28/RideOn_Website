using RideOn_API.Models;

namespace RideOn_API.DTOs
{
    public class RideRequestDto
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public VehicleType VehicleType { get; set; }
        public PricingMode PricingMode { get; set; }
        public decimal ProposedPrice { get; set; }
    }

    public class RideResponseDto
    {
        public int Id { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public string PricingMode { get; set; } = string.Empty;
        public decimal ProposedPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class BidDto
    {
        public int RideRequestId { get; set; }
        public decimal BidPrice { get; set; }
    }

    public class BidResponseDto
    {
        public int Id { get; set; }
        public int RideRequestId { get; set; }
        public int DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public decimal BidPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class AcceptBidDto
    {
        public string? PaymentMethod { get; set; }
    }
}

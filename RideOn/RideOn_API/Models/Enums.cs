namespace RideOn_API.Models
{
    public enum VehicleType { Bike, Car, Parcel }
    public enum PricingMode { Fixed, Bidding }
    public enum RideStatus { Pending, Negotiating, Accepted, Completed, Cancelled }
    public enum BidStatus { Pending, Accepted, Rejected }
}

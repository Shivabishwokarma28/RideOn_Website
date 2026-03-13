using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideOn_API.Data;
using RideOn_API.DTOs;
using RideOn_API.Models;

namespace RideOn_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RideController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RideController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("request")]
        public async Task<ActionResult<RideResponseDto>> PostRideRequest(RideRequestDto requestDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var rideRequest = new RideRequest
            {
                UserId = userId,
                Origin = requestDto.Origin,
                Destination = requestDto.Destination,
                VehicleType = requestDto.VehicleType,
                PricingMode = requestDto.PricingMode,
                ProposedPrice = requestDto.ProposedPrice,
                Status = RideStatus.Pending
            };

            _context.RideRequests.Add(rideRequest);
            await _context.SaveChangesAsync();

            return new RideResponseDto
            {
                Id = rideRequest.Id,
                Origin = rideRequest.Origin,
                Destination = rideRequest.Destination,
                VehicleType = rideRequest.VehicleType.ToString(),
                PricingMode = rideRequest.PricingMode.ToString(),
                ProposedPrice = rideRequest.ProposedPrice,
                Status = rideRequest.Status.ToString(),
                CreatedAt = rideRequest.CreatedAt
            };
        }

        [Authorize(Roles = "Driver")]
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<RideResponseDto>>> GetAvailableRides()
        {
            var rides = await _context.RideRequests
                .Where(r => r.Status == RideStatus.Pending)
                .Select(r => new RideResponseDto
                {
                    Id = r.Id,
                    Origin = r.Origin,
                    Destination = r.Destination,
                    VehicleType = r.VehicleType.ToString(),
                    PricingMode = r.PricingMode.ToString(),
                    ProposedPrice = r.ProposedPrice,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(rides);
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("bid")]
        public async Task<ActionResult<BidResponseDto>> PostBid(BidDto bidDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (driver == null) return BadRequest("Driver profile not found");

            var rideRequest = await _context.RideRequests.FindAsync(bidDto.RideRequestId);
            if (rideRequest == null) return NotFound("Ride request not found");
            if (rideRequest.Status != RideStatus.Pending) return BadRequest("Ride is no longer available for bidding");

            var bid = new Bid
            {
                RideRequestId = bidDto.RideRequestId,
                DriverId = driver.Id,
                BidPrice = bidDto.BidPrice,
                Status = BidStatus.Pending
            };

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            return new BidResponseDto
            {
                Id = bid.Id,
                RideRequestId = bid.RideRequestId,
                DriverId = bid.DriverId,
                DriverName = User.Identity?.Name ?? "Unknown",
                BidPrice = bid.BidPrice,
                Status = bid.Status.ToString(),
                CreatedAt = bid.CreatedAt
            };
        }

        [HttpPost("accept-bid/{bidId}")]
        public async Task<ActionResult> AcceptBid(int bidId, [FromBody] AcceptBidDto acceptDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var bid = await _context.Bids
                .Include(b => b.RideRequest)
                .FirstOrDefaultAsync(b => b.Id == bidId);

            if (bid == null) return NotFound("Bid not found");
            if (bid.RideRequest?.UserId != userId) return Forbid();
            if (bid.RideRequest.Status != RideStatus.Pending && bid.RideRequest.Status != RideStatus.Negotiating)
                return BadRequest("Ride is already accepted or cancelled");

            bid.Status = BidStatus.Accepted;
            bid.RideRequest.Status = RideStatus.Accepted;
            bid.RideRequest.DriverId = bid.DriverId;
            bid.RideRequest.FinalPrice = bid.BidPrice;

            // Create Payment
            var payment = new Payment
            {
                RideRequestId = bid.RideRequestId,
                Amount = bid.BidPrice,
                PaymentMethod = acceptDto.PaymentMethod ?? "Cash",
                Status = "Completed" // Mocking completion
            };
            _context.Payments.Add(payment);

            // Reject other bids
            var otherBids = await _context.Bids
                .Where(b => b.RideRequestId == bid.RideRequestId && b.Id != bidId)
                .ToListAsync();
            
            foreach (var ob in otherBids)
            {
                ob.Status = BidStatus.Rejected;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Bid accepted and payment processed via " + payment.PaymentMethod });
        }

        [HttpGet("my-rides")]
        public async Task<ActionResult<IEnumerable<RideResponseDto>>> GetMyRides()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var rides = await _context.RideRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RideResponseDto
                {
                    Id = r.Id,
                    Origin = r.Origin,
                    Destination = r.Destination,
                    VehicleType = r.VehicleType.ToString(),
                    PricingMode = r.PricingMode.ToString(),
                    ProposedPrice = r.ProposedPrice,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(rides);
        }

        [HttpGet("bids/{rideId}")]
        public async Task<ActionResult<IEnumerable<BidResponseDto>>> GetBidsForRide(int rideId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var ride = await _context.RideRequests.FindAsync(rideId);
            if (ride == null || ride.UserId != userId) return Forbid();

            var bids = await _context.Bids
                .Include(b => b.Driver)
                .ThenInclude(d => d!.User)
                .Where(b => b.RideRequestId == rideId)
                .Select(b => new BidResponseDto
                {
                    Id = b.Id,
                    RideRequestId = b.RideRequestId,
                    DriverId = b.DriverId,
                    DriverName = b.Driver!.User!.FullName ?? b.Driver.User.UserName!,
                    BidPrice = b.BidPrice,
                    Status = b.Status.ToString(),
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync();

            return Ok(bids);
        }

        [HttpGet("loyalty-points")]
        public async Task<ActionResult<int>> GetLoyaltyPoints()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var points = await _context.LoyaltyPoints
                .Where(l => l.UserId == userId)
                .SumAsync(l => l.Points);

            return Ok(points);
        }
    }
}

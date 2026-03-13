using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideOn_Web.Services;

namespace RideOn_Web.Controllers
{
    [Authorize(AuthenticationSchemes = "RideOnCookie")]
    public class DashboardController : Controller
    {
        private readonly ApiService _apiService;

        public DashboardController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> GetMyRides()
        {
            var response = await _apiService.GetAsync("ride/my-rides");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableRides()
        {
            var response = await _apiService.GetAsync("ride/available");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> PostRideRequest([FromBody] object data)
        {
            var response = await _apiService.PostAsync("ride/request", data);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> PostBid([FromBody] object data)
        {
            var response = await _apiService.PostAsync("ride/bid", data);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetBidsForRide(int id)
        {
            var response = await _apiService.GetAsync($"ride/bids/{id}");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> AcceptBid(int id, string paymentMethod)
        {
            var response = await _apiService.PostAsync($"ride/accept-bid/{id}", new { paymentMethod });
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetLoyaltyPoints()
        {
            var response = await _apiService.GetAsync("ride/loyalty-points");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }
    }
}

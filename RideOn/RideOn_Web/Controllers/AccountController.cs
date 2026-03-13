using Microsoft.AspNetCore.Mvc;
using RideOn_Web.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Text.Json;

namespace RideOn_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _apiService;

        public AccountController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Login() => View();
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginData)
        {
            var response = await _apiService.PostAsync("auth/login", loginData);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonDocument.Parse(content).RootElement;
                var token = data.GetProperty("token").GetString();
                var userName = data.GetProperty("userName").GetString();

                // 1. Store JWT in HttpOnly Cookie for ApiService to use
                Response.Cookies.Append("RideOnJWT", token, new CookieOptions { HttpOnly = true, Secure = true });

                // 2. Create MVC Session
                var claims = new List<Claim> { 
                    new Claim(ClaimTypes.Name, userName),
                    new Claim("Token", token) 
                };
                var identity = new ClaimsIdentity(claims, "RideOnCookie");
                await HttpContext.SignInAsync("RideOnCookie", new ClaimsPrincipal(identity));

                return Ok(new { userName });
            }

            return BadRequest(await response.Content.ReadAsStringAsync());
        }

        public class LoginRequest
        {
            public string UserName { get; set; }
            public string Password { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] object registerData)
        {
            var response = await _apiService.PostAsync("auth/register", registerData);
            
            if (response.IsSuccessStatusCode)
            {
                // Logic same as Login
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonDocument.Parse(content).RootElement;
                var token = data.GetProperty("token").GetString();
                var userName = data.GetProperty("userName").GetString();

                Response.Cookies.Append("RideOnJWT", token, new CookieOptions { HttpOnly = true, Secure = true });

                var claims = new List<Claim> { new Claim(ClaimTypes.Name, userName) };
                var identity = new ClaimsIdentity(claims, "RideOnCookie");
                await HttpContext.SignInAsync("RideOnCookie", new ClaimsPrincipal(identity));

                return Ok(new { userName });
            }

            return BadRequest(await response.Content.ReadAsStringAsync());
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("RideOnCookie");
            Response.Cookies.Delete("RideOnJWT");
            return RedirectToAction("Index", "Home");
        }
    }
}

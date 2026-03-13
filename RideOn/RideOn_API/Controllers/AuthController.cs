using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideOn_API.DTOs;
using RideOn_API.Models;
using RideOn_API.Services;
using RideOn_API.Data;

namespace RideOn_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly ApplicationDbContext _context;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService, ApplicationDbContext context)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            if (await UserExists(registerDto.UserName)) return BadRequest("Username is taken");

            var user = new ApplicationUser
            {
                UserName = registerDto.UserName.ToLower(),
                Email = registerDto.Email,
                FullName = registerDto.FullName
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded) return BadRequest(result.Errors);

            var roleResult = await _userManager.AddToRoleAsync(user, registerDto.Role);

            if (!roleResult.Succeeded) return BadRequest(roleResult.Errors);

            if (registerDto.Role == "Driver")
            {
                var driver = new Driver
                {
                    UserId = user.Id,
                    LicenseNumber = registerDto.LicenseNumber ?? "Unknown",
                    Vehicle = VehicleType.Car, // Default, can be updated later
                    IsOnline = true
                };
                _context.Drivers.Add(driver);
                await _context.SaveChangesAsync();
            }

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                UserName = user.UserName,
                Token = _tokenService.CreateToken(user, roles)
            };
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _userManager.Users
                .SingleOrDefaultAsync(x => x.UserName == loginDto.UserName.ToLower());

            if (user == null) return Unauthorized("Invalid username");

            var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);

            if (!result) return Unauthorized("Invalid password");

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                UserName = user.UserName!,
                Token = _tokenService.CreateToken(user, roles)
            };
        }

        private async Task<bool> UserExists(string username)
        {
            return await _userManager.Users.AnyAsync(x => x.UserName == username.ToLower());
        }
    }
}

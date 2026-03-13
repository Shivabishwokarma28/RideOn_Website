using RideOn_API.Models;

namespace RideOn_API.Services
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}

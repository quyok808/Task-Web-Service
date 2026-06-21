using System.Security.Claims;

namespace Shared.Authentication
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(IEnumerable<Claim> claims);
    }
}

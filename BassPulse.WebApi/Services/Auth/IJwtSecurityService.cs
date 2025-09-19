using System.Security.Claims;

namespace BassPulse.WebApi.Services.Auth
{
    public interface IJwtSecurityService
    {
        string CreateJwtToken(IList<Claim> claims);
    }
}

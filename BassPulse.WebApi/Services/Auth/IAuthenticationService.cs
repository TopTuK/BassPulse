using BassPulse.AppDomain.Models.UserProfile;
using System.Collections.Generic;
using System.Security.Claims;

namespace BassPulse.WebApi.Services.Auth
{
    public interface IAuthenticationService
    {
        Task<IUserProfile> AuthenticateAsync(string schemeName, IEnumerable<Claim> claims, IDictionary<string, string> metadata);
    }
}

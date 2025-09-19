using BassPulse.AccountService;
using BassPulse.AppDomain.Models.UserProfile;
using System.Security.Authentication;
using System.Security.Claims;
using static BassPulse.AccountService.ProfileService;

namespace BassPulse.WebApi.Services.Auth
{
    public class AuthenticationService : IAuthenticationService
    {
        private record AuthInfo
        {
            public string? Sub { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Email { get; set; }
        }

        private readonly ILogger<AuthenticationService> _logger;

        private readonly string _googleSchemeName;
        private readonly string _oidcSchemeName;

        private readonly ProfileServiceClient _profileServiceClient;

        public AuthenticationService(
            ILogger<AuthenticationService> logger,
            IConfiguration configuration,
            ProfileServiceClient profileServiceClient)
        {
            _logger = logger;

            _googleSchemeName = configuration["Auth:Google:Name"] ?? "google";
            _oidcSchemeName = configuration["Auth:Oidc:Name"] ?? "oidc";

            _profileServiceClient = profileServiceClient;
        }

        private static AuthInfo GetGoogleAuthInfo(IEnumerable<Claim> claims) => new()
        {
            Sub = claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?
                .Value,
            FirstName = claims
                .FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?
                .Value,
            LastName = claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Surname)?
                .Value,
            Email = claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email)?
                .Value,
        };

        private static AuthInfo GetOidcAuthInfo(IEnumerable<Claim> claims)
        {
            var sub = claims
                .FirstOrDefault(c => c.Type == "sub")?
                .Value;
            var name = claims
                .FirstOrDefault(c => c.Type == "name")?
                .Value;
            var email = claims
                .FirstOrDefault(c => c.Type == "email")?
                .Value;

            if (name != null)
            {
                var splitName = name.Split(' ');
                var firstName = splitName[0];
                var lastName = string.Empty;

                if (splitName.Length > 1)
                {
                    lastName = splitName[1].Trim();
                }

                return new()
                {
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Sub = sub,
                };
            }

            return new()
            {
                Email = email,
                FirstName = sub ?? "Anonymous",
                LastName = string.Empty,
                Sub = sub,
            };
        }

        private AuthInfo GetAuthInfo(string schemeName, IEnumerable<Claim> claims)
        {
            _logger.LogInformation("AuthenticationService::GetAuthInfo: begin get user auth info. Scheme name={schemeName}", 
                schemeName);

            if (schemeName == _googleSchemeName)
            {
                return GetGoogleAuthInfo(claims);
            }
            else if (schemeName == _oidcSchemeName)
            {
                return GetOidcAuthInfo(claims);
            }
            else
            {
                _logger.LogCritical("AuthenticationService::GetAuthInfo: Unknown scheme name \"{schemeName}\"", schemeName);
                throw new AuthenticationException($"Unknown scheme name \"{schemeName}\"");
            }
        }

        public async Task<IUserProfile> AuthenticateAsync(string schemeName, IEnumerable<Claim> claims, IDictionary<string, string> metadata)
        {
            _logger.LogInformation("AuthenticationService::AuthenticateAsync: Start authenticating user with scheme \"{schemeName}\"", schemeName);

            var authInfo = GetAuthInfo(schemeName, claims);
            _logger.LogInformation("AuthenticationService::AuthenticateAsync: UserInfo: {usrEmail} {usrFirstName} {usrLastName}",
                authInfo.Email, authInfo.FirstName, authInfo.LastName);

            if (authInfo.Email == null)
            {
                _logger.LogError("AuthenticationService::AuthenticateAsync:  user email claim is null");
                throw new AuthenticationException("User email claim is null");
            }

            try
            {
                var userInfo = new UserInfo
                {
                    Email = authInfo.Email,
                    FirstName = authInfo.FirstName,
                    LastName = authInfo.LastName,
                };

                _logger.LogInformation("AuthenticationService::AuthenticateAsync: GetOrCreateAccountAsync call");
                var userProfile = await _profileServiceClient.GetOrCreateAccountAsync(userInfo);
                _logger.LogInformation("AuthenticationService::AuthenticateAsync: GetOrCreateAccountAsync response: {usrId} {usrEmail} {usrFirstName}",
                    userProfile.Id, userProfile.Email, userProfile.FirstName);

                return UserFactory.CreateUser(
                    userProfile.Id,
                    userProfile.Email,
                    userProfile.FirstName,
                    userProfile.LastName,
                    (AccountType)userProfile.AccountType,
                    userProfile.CreatedDate.ToDateTime()
                );
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AuthenticationService::AuthenticateAsync: exception raised. Msg: {exMsg}", ex.Message);
                throw new AuthenticationException("Inner exception raised.", ex);
            }
        }
    }
}

using BassPulse.AppDomain.Models.UserProfile;
using BassPulse.WebApi.Services.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BassPulse.WebApi.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;

        private readonly IConfiguration _configuration;
        private readonly Services.Auth.IAuthenticationService _authenticationService;
        private readonly IJwtSecurityService _jwtSecurityService;

        public AuthController(ILogger<AuthController> logger, IConfiguration configuration,
            Services.Auth.IAuthenticationService authenticationService, IJwtSecurityService jwtSecurityService)
        {
            _logger = logger;

            _configuration = configuration;

            _authenticationService = authenticationService;
            _jwtSecurityService = jwtSecurityService;
        }

        [HttpGet]
        public IActionResult SignInGoogle()
        {
            _logger.LogInformation("AuthController::SignInGoogle: Start Google authentication");

            var schemeName = _configuration["Auth:Google:Name"];
            if (schemeName == null)
            {
                _logger.LogError("AuthController::SignInGoogle: scheme name is null for Google Auth");
                return BadRequest("Google scheme name is null");
            }

            var props = new AuthenticationProperties
            {
                RedirectUri = new PathString("/auth/SinginCallback"),
                Items =
                {
                    { "scheme", schemeName },
                }
            };

            _logger.LogInformation("AuthController::SignInGoogle: Start Google challenge with scheme name {schemeName}", schemeName);
            return Challenge(props, schemeName);
        }

        [HttpGet]
        public IActionResult SignInOidc()
        {
            _logger.LogInformation("AuthController::SignInOidc: start Oidc authentication");

            var schemeName = _configuration["Auth:Oidc:Name"];
            if (schemeName == null)
            {
                _logger.LogError("AuthController::SignInOidc: scheme name is null");
                return BadRequest("Scheme name is null");
            }

            var props = new AuthenticationProperties
            {
                RedirectUri = new PathString("/auth/SinginCallback"),
                Items =
                {
                    { "scheme", schemeName }
                }
            };

            _logger.LogInformation("AuthController::SignInOidc: Start Oidc challenge with scheme name {schemeName}", schemeName);
            return Challenge(props, schemeName);
        }

        [AllowAnonymous]
        public async Task<IActionResult> SinginCallback()
        {
            _logger.LogInformation("AuthController::SinginCallback: Start authentication callback.");

            // Read the outcome of external auth
            var tempAuthName = _configuration["Auth:TempCookieName"];
            if (tempAuthName == null)
            {
                _logger.LogError("AuthController::SinginCallback: AuthTempCookieName is null");
                return LocalRedirect(new PathString("/"));
            }

            _logger.LogInformation("AuthController::SinginCallback: begin read external authentication");
            var authResult = await HttpContext.AuthenticateAsync(tempAuthName);

            if (!authResult.Succeeded)
            {
                _logger.LogError("AuthController::SinginCallback: Can't read the outcome of external authentication");
                return LocalRedirect(new PathString("/"));
            }

            // Read metadata with scheme
            var metadata = authResult.Properties.Items;
            if ((metadata == null) || (!metadata.ContainsKey("scheme")) || (string.IsNullOrEmpty(metadata["scheme"])))
            {
                _logger.LogError("AuthController::SinginCallback: Metadata doesn't contain scheme");
                return LocalRedirect(new PathString("/"));
            }

            var schemeName = metadata["scheme"]!;
            _logger.LogInformation("AuthController::SinginCallback: authentication scheme name is \"{schemeName}\"", schemeName);

            try
            {
                var user = await _authenticationService.AuthenticateAsync(
                    schemeName: schemeName,
                    claims: authResult.Principal.Claims,
                    metadata: metadata!
                );

                _logger.LogInformation("AuthController::SinginCallback: Authenticated user {usrId} {usrEmail} {usrFirstName}",
                    user.Id, user.Email, user.FirstName);

                var accountType = user.AccountType switch
                {
                    AccountType.Free => "Free",
                    AccountType.Paid => "Paid",
                    _ => throw new NotImplementedException(),
                };

                var claims = new List<Claim>
                {
                    new("sub", user.Id.ToString()),
                    new("email", user.Email),
                    new("AccountType", accountType),
                    new("UserId", user.Id.ToString())
                };

                // Create JWT token
                var jwtToken = _jwtSecurityService.CreateJwtToken(claims);

                HttpContext.Response
                    .Cookies
                    .Append(
                        _configuration["Auth:AuthDefaultSchemeName"]!,
                        jwtToken,
                        options: new CookieOptions()
                        {
                            MaxAge = TimeSpan.FromDays(1)
                        }
                    );

                await HttpContext.SignOutAsync(tempAuthName);

                _logger.LogInformation("AuthController::SinginCallback: Success SignIn user");
                return LocalRedirect(new PathString("/profile"));
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "AuthController::SinginCallback: Can't authentificate user");
                return LocalRedirect(new PathString("/"));
            }
        }

        public async Task<IActionResult> Logout()
        {
            _logger.LogInformation("AuthController::Logout: start logout user");

            var userId = User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)
                ?.Value;
            var email = User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email)
                ?.Value;
            _logger.LogInformation("AuthController::Logout: sign out user {0} {1}", userId, email);

            HttpContext.Response
                .Cookies
                .Delete(_configuration["Auth:AuthDefaultSchemeName"]!);

            _logger.LogInformation("AuthController::Logout: removed cookie for user with Id={0}", userId);
            return await Task.FromResult(LocalRedirect(new PathString("/")));
        }
    }
}

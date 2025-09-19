using BassPulse.AccountService;
using BassPulse.UserProjectService;
using BassPulse.WebApi.Middlewares;
using BassPulse.WebApi.Models.Project;
using BassPulse.WebApi.Services.Audio;
using BassPulse.WebApi.Services.Auth;
using BassPulse.WebApi.Services.Project;
using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

static void ConfigureServices(IServiceCollection services)
{
    // Singleton
    services.AddSingleton<IJwtSecurityService, JwtSecurityService>();

    // Scoped
    services.AddScoped<UserAuthMiddleware>();
    services.AddScoped<UserIdMiddleware>();
    services.AddScoped<IAuthenticationService, AuthenticationService>();

    services.AddScoped<IProjectCacheService, ProjectCacheService>();
    services.AddScoped<IFileUploadService, FileUploadService>();
    services.AddScoped<IProjectService, ProjectService>();
    services.AddScoped<IAudioService, AudioService>();
}

static void ConfigureOptions(IServiceCollection services, IConfiguration configuration)
{
    services.Configure<FileUploadSettings>(configuration.GetSection(nameof(FileUploadSettings)));
}

// Configure logger
// https://github.com/serilog/serilog-aspnetcore
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    var configuration = builder.Configuration;

    /* ADD AUTHENTICATION */
    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddCookie(configuration["Auth:AuthDefaultSchemeName"]!, options =>
        {
            options.Cookie.Name = configuration["Auth:AuthDefaultSchemeName"];
            options.ExpireTimeSpan = TimeSpan.FromDays(7.0);

            // TODO: change this
            options.Cookie.HttpOnly = false;

            options.LoginPath = new PathString("/login");
        })
        .AddJwtBearer(options =>
        {
            options.SaveToken = true;

            // https://metanit.com/sharp/aspnet6/13.2.php
            options.TokenValidationParameters = new TokenValidationParameters
            {
                // Validate publisher (issuer) of token
                ValidateIssuer = true,
                ValidIssuer = configuration["Auth:Jwt:ValidIssuer"],

                // Validate consumer (audience) of token
                ValidateAudience = true,
                ValidAudience = configuration["Auth:Jwt:ValidAudience"],

                // Validate lifetime of token
                ValidateLifetime = true,

                // Validate signature key
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Auth:Jwt:Key"]!)),
                ValidateIssuerSigningKey = true,
            };

            /*
            options.Events = new JwtBearerEvents()
            {
                OnMessageReceived = @event =>
                {
                    return Task.CompletedTask;
                },
                OnTokenValidated = @event =>
                {
                    return Task.CompletedTask;
                },
                OnForbidden = @event =>
                {
                    return Task.CompletedTask;
                },
                OnAuthenticationFailed = @event =>
                {
                    return Task.CompletedTask;
                }
            };
            */
        })
        .AddCookie(configuration["Auth:TempCookieName"]!)
        .AddGoogle(configuration["Auth:Google:Name"]!, options =>
        {
            options.ClientId = configuration["Auth:Google:ClientId"]!;
            options.ClientSecret = configuration["Auth:Google:ClientSecret"]!;

            options.CallbackPath = configuration["Auth:Google:CallbackUrl"]!;
            options.SignInScheme = configuration["Auth:TempCookieName"]!;
        })
        .AddOpenIdConnect(configuration["Auth:Oidc:Name"]!, options =>
        {
            options.Authority = configuration["Auth:Oidc:Authority"]!;

            options.ClientId = configuration["Auth:Oidc:ClientId"];
            options.ClientSecret = configuration["Auth:Oidc:ClientSecret"];

            // Set the callback path, so it will call back to.
            options.CallbackPath = new PathString(configuration["Auth:Oidc:CallbackUrl"]);

            // Set response type to code
            options.ResponseType = OpenIdConnectResponseType.Code;

            // Configure the scope
            options.Scope.Clear();
            options.Scope.Add("openid");

            // save tokens
            options.SaveTokens = true;

            options.Events.OnAuthorizationCodeReceived = async (context) =>
            {
                var request = context.HttpContext.Request;
                var redirectUri = context
                    .Properties
                    ?.Items[OpenIdConnectDefaults.RedirectUriForCodePropertiesKey] ?? "/";
                var code = context.ProtocolMessage.Code;

                using var client = new HttpClient();
                var discoResponsee = await client.GetDiscoveryDocumentAsync(options.Authority);

                var tokenResponse = await client.RequestAuthorizationCodeTokenAsync(new AuthorizationCodeTokenRequest
                {
                    Address = discoResponsee.TokenEndpoint,
                    ClientId = options.ClientId!,
                    ClientSecret = options.ClientSecret,
                    Code = code,
                    RedirectUri = redirectUri,
                });

                if (tokenResponse.IsError)
                {
                    // Error handler
                    throw new Exception("OpenIdConnect::Bad auth. Can't exchange code for access token and id token");
                }

                var accessToken = tokenResponse.AccessToken ?? string.Empty;
                var idToken = tokenResponse.IdentityToken ?? string.Empty;

                context.HandleCodeRedemption(accessToken, idToken);
            };

            options.MapInboundClaims = false;
            options.SignInScheme = configuration["Auth:TempCookieName"]!;
        });

    // Add polices
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("Free", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("AccountType", "Free");
        });

        options.AddPolicy("Paid", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("AccountType", "Paid");
        });
    });

    // Configure options
    ConfigureOptions(builder.Services, configuration);

    // Configure application services
    ConfigureServices(builder.Services);

    // Add GrpcClients
    builder.Services.AddGrpcClient<ProfileService.ProfileServiceClient>(o =>
    {
        o.Address = new Uri("https://localhost:7241");
    });
    builder.Services.AddGrpcClient<UserProjectService.UserProjectServiceClient>(o =>
    {
        o.Address = new Uri("https://localhost:7241");
    });

    // Add memory cache
    builder.Services.AddMemoryCache();

    // Add Orleans client
    builder.UseOrleansClient(client =>
    {
        client.UseLocalhostClustering();
    });

    // Add controllers to the container
    builder.Services.AddControllersWithViews();

    /* BUILD */
    var app = builder.Build();

    // Configure the HTTP request pipeline
    if (!app.Environment.IsDevelopment())
    {
        // The default HSTS value is 30 days. You may want to change this for production scenarios
        // see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
        app.UseHttpsRedirection();
    }

    app.UseStaticFiles();
    app.UseRouting();

    // https://habr.com/ru/articles/468401/
    app.UseMiddleware<UserAuthMiddleware>();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<UserIdMiddleware>();

#pragma warning disable ASP0014 // Suggest using top level route registrations
    app.UseEndpoints(endpoints =>
    {
        endpoints.MapControllerRoute(
            name: "default",
            pattern: "api/{controller}/{action=Index}/{id?}"
        );
    });
#pragma warning restore ASP0014 // Suggest using top level route registrations

    if (app.Environment.IsDevelopment())
    {
        app.UseSpa(spa =>
        {
            spa.UseProxyToSpaDevelopmentServer("http://localhost:5173");
        });
    }
    else
    {
        app.MapFallbackToFile("index.html");
    }

    /* RUN APP */
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
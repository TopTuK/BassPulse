using BassPulse.AppDomain.Models.UserProfile;
using BassPulse.AppDomain.Repository;
using BassPulse.AppDomain.Repository.Entities;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace BassPulse.AccountService.Services
{
    public class AccountService(ILogger<AccountService> logger, AppDbContext dbContext) 
        : ProfileService.ProfileServiceBase
    {
        private readonly ILogger<AccountService> _logger = logger;
        private readonly AppDbContext _dbContext = dbContext;

        public override async Task<UserProfile> GetOrCreateAccount(UserInfo request, ServerCallContext context)
        {
            _logger.LogInformation("AccountService::GetOrCreateAccount: email={usrEmail}, first name={usrFirstName}, last name={usrLastName}",
                request.Email, request.FirstName, request.LastName);

            try
            {
                var dbUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Email == request.Email);
                _logger.LogInformation("AccountService::GetOrCreateAccount: User with {usrEmail}. IsExist={usrExist}",
                    request.Email, (dbUser != null));

                // Check if user exists
                if (dbUser == null)
                {
                    var firstName = string.IsNullOrEmpty(request.FirstName)
                        ? "Bass"
                        : request.FirstName;
                    var lastName = string.IsNullOrEmpty(request.LastName)
                        ? "Player"
                        : request.LastName;

                    // Create new user
                    var createdDate = DateTime.UtcNow;
                    dbUser = new UserProfileEntity
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        Email = request.Email,
                        CreatedDate = createdDate,
                        AccountType = AccountType.Free,
                    };

                    _logger.LogInformation("AccountService::GetOrCreateAccount: Creating new user: {usrEmail} {usrFirstName} {usrLastName}",
                        request.Email, firstName, lastName);
                    await _dbContext.Users.AddAsync(dbUser);
                    await _dbContext.SaveChangesAsync();

                    _logger.LogInformation("AccountService::GetOrCreateAccount: return new user. Id={usrId}, Email={usrEmail}",
                        dbUser.Id, dbUser.Email);
                    return new UserProfile
                    {
                        Id = dbUser.Id,
                        Email = dbUser.Email,
                        FirstName = dbUser.FirstName,
                        LastName = dbUser.LastName,
                        CreatedDate = Timestamp.FromDateTime(DateTime.SpecifyKind(createdDate, DateTimeKind.Utc)),
                        AccountType = (int)dbUser.AccountType,
                    };
                }
                else // User exists
                {
                    _logger.LogInformation("AccountService::GetOrCreateAccount: return existing user: {usrId} {usrEmail} {usrFirstName} {usrLastName}",
                        dbUser.Id, dbUser.Email, dbUser.FirstName, dbUser.LastName);
                    return new UserProfile
                    {
                        Id = dbUser.Id,
                        Email = dbUser.Email,
                        FirstName = dbUser.FirstName,
                        LastName = dbUser.LastName,
                        CreatedDate = Timestamp.FromDateTime(DateTime.SpecifyKind(dbUser.CreatedDate, DateTimeKind.Utc)),
                        AccountType = (int)dbUser.AccountType,
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AccountService::GetOrCreateAccount: exception raised. Msg={exMsg}", 
                    ex.Message);
                throw new RpcException(new Status(StatusCode.Internal, ex.Message, ex));
            }
        }
    }
}

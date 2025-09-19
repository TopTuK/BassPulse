using BassPulse.AppDomain.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BassPulse.AppDomain.Repository
{
    /* 
     * dotnet ef --startup-project ../BassPulse.WebApi/ migrations add InitialCreate
     * dotnet ef --startup-project ../BassPulse.AccountService/ migrations add InitialCreate
     * dotnet ef --startup-project ../BassPulse.WebApi/ database update
    */
    public class AppDbContext : DbContext
    {
        private readonly ILogger<AppDbContext> _logger;
        private readonly IConfiguration _configuration;

        public DbSet<UserProfileEntity> Users { get; set; }
        public DbSet<AudioProjectEntity> AudioProjects { get; set; }

        public AppDbContext(ILogger<AppDbContext> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            _logger.LogInformation("AppDbContext::OnConfiguring: start configuration database context");

            var connectionString = _configuration.GetConnectionString("BassPulseDatabase");
            if (connectionString == null)
            {
                _logger.LogCritical("AppDbContext::OnConfiguring: connection string is null");
                throw new Exception("Databse connection string is null");
            }

            _logger.LogInformation("AppDbContext::OnConfiguring: using connection string: \"{connectionString}\"", 
                connectionString);
            optionsBuilder.UseNpgsql(connectionString);

            _logger.LogInformation("AppDbContext::OnConfiguring: end configuration database context");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserProfileEntity>()
                .HasMany(usr => usr.AudioProjects)
                .WithOne(prj => prj.User)
                .HasForeignKey(prj => prj.UserId)
                .IsRequired();

            base.OnModelCreating(builder);
        }
    }
}

using BankAPIMiddleware.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankAPIMiddleware.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<ApiKey> ApiKeys { get; set; }

        private const string CONNECTION_STRING_NAME = "Default";

        private readonly IConfiguration _configuration;

        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string? connectionString = _configuration.GetConnectionString(CONNECTION_STRING_NAME);

            if (string.IsNullOrEmpty(connectionString))
                throw new MissingFieldException($"Failed to get '{CONNECTION_STRING_NAME}' connection string");

            options.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>()
                        .Property(c => c.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Account>()
                        .Property(a => a.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<ApiKey>()
                        .Property(k => k.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");
        }
    }
}

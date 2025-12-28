using Microsoft.EntityFrameworkCore;

namespace SecureApplicationUser.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<SecretItem> Secrets => Set<SecretItem>();
    }
}

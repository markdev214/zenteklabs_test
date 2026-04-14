using AssessmentProductAPI.DatabaseContext.Seeds;
using AssessmentProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AssessmentProductAPI.DatabaseContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AppUserSeeds());
            modelBuilder.ApplyConfiguration(new ProductSeeds());
        }
    }
}

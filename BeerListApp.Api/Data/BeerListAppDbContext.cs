using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeerListApp.Api.Data
{
    public class BeerListAppDbContext : IdentityDbContext
    {
        public DbSet<Beer> Beers { get; set; }

        public BeerListAppDbContext(
            DbContextOptions<BeerListAppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure model-managed seed data.
            //modelBuilder.Entity<Beer>()
            //    .HasData(DatabaseSeeder.GetBeers());

            modelBuilder.Entity<IdentityRole>()
                .HasData(DatabaseSeeder.GetRoles());
        }
    }
}
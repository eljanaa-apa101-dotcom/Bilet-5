using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Steak_House.Models;


namespace Steak_House.Data
{
    public class AppDbContext : IdentityDbContext<Steak_House.Models.AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Chefs> Chefs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Chefs>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Image)
                    .IsRequired();

                entity.Property(e => e.Description)
                    .HasMaxLength(500);
            });
        }
    }
}

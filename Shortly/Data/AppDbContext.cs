using Microsoft.EntityFrameworkCore;
using Shortly.Models;

namespace Shortly.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<UrlMapping> UrlMappings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UrlMapping>(entity =>
            {
                entity.Property(x => x.OriginalUrl).HasMaxLength(2048);
                entity.Property(x => x.ShortCode).HasMaxLength(20);
                entity.HasIndex(x => x.ShortCode).IsUnique();
            });
        }
    }
}
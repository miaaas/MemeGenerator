using Microsoft.EntityFrameworkCore;
using MemeCreator.API.Models;

namespace MemeCreator.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<MemeConfiguration> MemeConfigurations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MemeConfiguration>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TopText).IsRequired().HasMaxLength(500);
                entity.Property(e => e.BottomText).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FontFamily).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TextColor).IsRequired().HasMaxLength(20);
                entity.Property(e => e.StrokeColor).IsRequired().HasMaxLength(20);
                entity.Property(e => e.WatermarkPosition).HasMaxLength(50);
            });
        }
    }
}

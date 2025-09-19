using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Models;

namespace TWS.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Story> Stories { get; set; }
        public DbSet<Broadcast> Broadcasts { get; set; }
        public DbSet<Theme> Themes { get; set; }
        public DbSet<Series> Series { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Story>()
                .HasMany(s => s.Themes)
                .WithMany(t => t.Stories)
                .UsingEntity<Dictionary<string, object>>(
                    "StoryTheme",
                    j => j.HasOne<Theme>()
                    .WithMany()
                    .HasForeignKey("ThemeId")
                    .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Story>()
                    .WithMany()
                    .HasForeignKey("StoryId")
                    .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("StoryId", "ThemeId");
                        j.ToTable("StoryTheme");
                    });

            // avoid dupes
            modelBuilder.Entity<Theme>()
                .HasIndex(t => new { t.Name, t.Type })
                .IsUnique();

        }
    }
}

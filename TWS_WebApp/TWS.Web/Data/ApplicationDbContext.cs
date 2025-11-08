using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using TWS.Web.Models;

namespace TWS.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public DbSet<Story> Stories { get; set; }
        public DbSet<Broadcast> Broadcasts { get; set; }
        public DbSet<Theme> Themes { get; set; }
        public DbSet<Series> Series { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ScheduledBroadcast> ScheduledBroadcasts { get; set; }
        public DbSet<SiteContent> SiteContent { get; set; }
        public DbSet<ProposedSiteEdit> ProposedSiteEdits { get; set; }
        public DbSet<SiteContentLog> SiteContentLogs { get; set; }
        public DbSet<StaffMember> StaffMembers { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<AuditLog>().HasIndex(a => a.TimestampUtc);
            modelBuilder.Entity<AuditLog>().HasIndex(a => a.UserId);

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

            // SiteContent configuration
            modelBuilder.Entity<SiteContent>()
                .HasIndex(sc => new { sc.Page, sc.ElementKey })
                .IsUnique();
            modelBuilder.Entity<SiteContent>()
                .HasIndex(sc => sc.Page);
            modelBuilder.Entity<SiteContent>()
                .HasIndex(sc => sc.LastModified);

            // ProposedSiteEdit configuration
            modelBuilder.Entity<ProposedSiteEdit>()
                .HasOne(p => p.SiteContent)
                .WithMany()
                .HasForeignKey(p => p.SiteContentId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProposedSiteEdit>()
                .HasIndex(p => p.Status);
            modelBuilder.Entity<ProposedSiteEdit>()
                .HasIndex(p => p.SubmittedBy);
            modelBuilder.Entity<ProposedSiteEdit>()
                .HasIndex(p => p.SubmittedAt);
            modelBuilder.Entity<ProposedSiteEdit>()
                .HasIndex(p => new { p.Page, p.ElementKey, p.Status });

            // SiteContentLog configuration
            modelBuilder.Entity<SiteContentLog>()
                .HasIndex(l => new { l.Page, l.ElementKey });
            modelBuilder.Entity<SiteContentLog>()
                .HasIndex(l => l.Timestamp);
            modelBuilder.Entity<SiteContentLog>()
                .HasIndex(l => l.ActorUserId);

            base.OnModelCreating(modelBuilder);

        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();

            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted))
            {
                if (entry.Entity is AuditLog)
                {
                    continue;
                }

                var auditEntry = new AuditEntry(entry)
                {
                    TableName = entry.Metadata.GetTableName(),
                    Action = entry.State.ToString()
                };

                foreach (var prop in entry.Properties.Where(p => p.Metadata.IsPrimaryKey()))
                {
                    auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue;
                }

                foreach (var prop in entry.Properties)
                {
                    string propName = prop.Metadata.Name;
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.NewValues[propName] = prop.CurrentValue;
                            break;
                        case EntityState.Deleted:
                            auditEntry.OldValues[propName] = prop.OriginalValue;
                            break;
                        case EntityState.Modified:
                            if (prop.IsModified)
                            {
                                auditEntry.OldValues[propName] = prop.OriginalValue;
                                auditEntry.NewValues[propName] = prop.CurrentValue;
                            }
                            break;
                    }
                }
                auditEntries.Add(auditEntry);
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            if (auditEntries.Any())
            {
                var ctx = _httpContextAccessor.HttpContext;
                var userId = ctx?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var username = ctx?.User?.Identity?.Name;
                var ip = ctx?.Connection?.RemoteIpAddress?.ToString();
                var ua = ctx?.Request?.Headers["User-Agent"].ToString();
                var correlation = ctx?.TraceIdentifier;

                foreach (var a in auditEntries)
                {
                    var audit = new AuditLog
                    {
                        Action = a.Action,
                        TableName = a.TableName ?? string.Empty,
                        KeyValues = JsonSerializer.Serialize(a.KeyValues),
                        OldValues = a.OldValues.Count > 0 ? JsonSerializer.Serialize(a.OldValues) : null,
                        NewValues = a.NewValues.Count > 0 ? JsonSerializer.Serialize(a.NewValues) : null,
                        Details = null,
                        TimestampUtc = DateTime.UtcNow,
                        IpAddress = ip,
                        UserAgent = ua,
                        CorrelationId = correlation,
                        UserId = userId,
                        Username = username
                    };

                    AuditLogs.Add(audit);
                }

                await base.SaveChangesAsync(cancellationToken);
            }
            return result;
        }


        private class AuditEntry
        {
            public AuditEntry(EntityEntry entry)
            {
                Entry = entry;
            }
            public EntityEntry Entry { get; }
            public string? TableName { get; set; }
            public string? Action { get; set; }
            public Dictionary<string, object?> KeyValues { get; } = new();
            public Dictionary<string, object?> OldValues { get; } = new();
            public Dictionary<string, object?> NewValues { get; } = new();

        }
    }
}

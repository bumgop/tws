using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;

namespace TWS.Web.Services
{
    public class BroadcastSchedulerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BroadcastSchedulerService> _logger;

        public BroadcastSchedulerService(IServiceProvider serviceProvider, ILogger<BroadcastSchedulerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var auditLogger = scope.ServiceProvider.GetRequiredService<IAuditLogger>();

                    var now = DateTime.UtcNow;
                    var dueBroadcasts = await context.ScheduledBroadcasts
                        .Include(sb => sb.Story)
                        .Where(sb => !sb.IsPublished && sb.ScheduledDateTime <= now)
                        .ToListAsync(stoppingToken);

                    foreach (var broadcast in dueBroadcasts)
                    {
                        // Make story publicly visible
                        broadcast.Story.PublishDate = broadcast.ScheduledDateTime.Date;
                        broadcast.IsPublished = true;

                        await auditLogger.LogAsync("BroadcastPublished", 
                            $"Story '{broadcast.Story.Title}' published via scheduled broadcast", 
                            "Stories", 
                            new { StoryId = broadcast.StoryId });

                        _logger.LogInformation($"Published scheduled broadcast for story: {broadcast.Story.Title}");
                    }

                    if (dueBroadcasts.Any())
                    {
                        await context.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing scheduled broadcasts");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Check every minute
            }
        }
    }
}
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;

namespace TWS.Web.Services
{
    public class AuditRetentionService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AuditRetentionService> _logger;

        public AuditRetentionService(IServiceProvider serviceProvider, ILogger<AuditRetentionService> logger)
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
                    
                    var cutoffDate = DateTime.UtcNow.AddDays(-90); // Keep logs for 90 days
                    var oldLogs = await context.AuditLogs
                        .Where(l => l.TimestampUtc < cutoffDate)
                        .ToListAsync(stoppingToken);
                    
                    if (oldLogs.Any())
                    {
                        context.AuditLogs.RemoveRange(oldLogs);
                        await context.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation($"Cleaned up {oldLogs.Count} old audit logs");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during audit log cleanup");
                }

                await Task.Delay(TimeSpan.FromDays(1), stoppingToken); // Run daily
            }
        }
    }
}
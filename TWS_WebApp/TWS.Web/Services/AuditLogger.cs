using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Services
{
    public class AuditLogger : IAuditLogger
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpCtx;

        public AuditLogger(ApplicationDbContext db, IHttpContextAccessor httpCtx)
        {
            _db = db;
            _httpCtx = httpCtx;
        }

        public async Task LogAsync(string action, string? details = null, string? tableName = null, object? keyValues = null, object? oldValues = null, object? newValues = null)
        {
            var ctx = _httpCtx.HttpContext;
            var userId = ctx?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var username = ctx?.User?.Identity?.Name;

            var audit = new AuditLog
            {
                Action = action,
                Details = details,
                TableName = tableName ?? string.Empty,
                KeyValues = keyValues != null ? JsonSerializer.Serialize(keyValues) : string.Empty,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                TimestampUtc = DateTime.UtcNow,
                IpAddress = ctx?.Connection?.RemoteIpAddress?.ToString(),
                UserAgent = ctx?.Request?.Headers["User-Agent"].ToString(),
                CorrelationId = ctx?.TraceIdentifier,
                UserId = userId,
                Username = username
            };

            _db.AuditLogs.Add(audit);
            await _db.SaveChangesAsync();
        }
    }
}

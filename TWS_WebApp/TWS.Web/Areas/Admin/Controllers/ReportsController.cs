using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Logs(int page = 1, int pageSize = 25)
        {
            var logs = _context.AuditLogs
                .OrderByDescending(l => l.TimestampUtc);

            var paginatedLogs = await PaginatedList<AuditLog>.CreateAsync(logs, page, pageSize);
            return View(paginatedLogs);
        }

        public async Task<IActionResult> LogDetails(int id)
        {
            var item = await _context.AuditLogs.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> GenerateReport(DateTime? fromDate, DateTime? toDate, string actions, string username, string format = "csv")
        {
            var query = _context.AuditLogs.AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(l => l.TimestampUtc >= fromDate.Value);
            
            if (toDate.HasValue)
                query = query.Where(l => l.TimestampUtc <= toDate.Value);
            
            if (!string.IsNullOrEmpty(actions))
            {
                var actionList = actions.Split(',').Select(a => a.Trim()).ToList();
                query = query.Where(l => actionList.Contains(l.Action));
            }
            
            if (!string.IsNullOrEmpty(username))
                query = query.Where(l => l.Username.Contains(username));

            var logs = await query.OrderByDescending(l => l.TimestampUtc).ToListAsync();

            if (format == "csv")
            {
                var csv = GenerateCsvReport(logs);
                var fileName = $"audit_logs_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
            }

            return BadRequest("Unsupported format");
        }

        private string GenerateCsvReport(List<AuditLog> logs)
        {
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Timestamp,Action,Username,Table,IP Address,Details");
            
            foreach (var log in logs)
            {
                csv.AppendLine($"\"{log.TimestampUtc:yyyy-MM-dd HH:mm:ss}\",\"{log.Action}\",\"{log.Username ?? "Anonymous"}\",\"{log.TableName}\",\"{log.IpAddress}\",\"{log.Details?.Replace("\"", "\"\"")}\"");
            }
            
            return csv.ToString();
        }
    }
}

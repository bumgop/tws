namespace TWS.Web.Services
{
    public interface IAuditLogger
    {
        Task LogAsync(string action, 
            string? details = null, 
            string? tableName = null,
            object? keyValues = null, 
            object? oldValues = null, 
            object? newValues = null);
    }
}

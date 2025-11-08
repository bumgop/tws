# Development Guidelines

## Code Quality Standards

### Formatting and Style
- **Line Endings**: CRLF (Windows-style) used consistently across all files
- **Indentation**: 4 spaces for C# code, 4 spaces for JavaScript
- **Braces**: Opening braces on same line for JavaScript, new line for C#
- **Nullable Reference Types**: Enabled project-wide with explicit null handling using `?` operator
- **Implicit Usings**: Enabled in project configuration to reduce boilerplate

### Naming Conventions
- **Classes**: PascalCase (e.g., `ApplicationDbContext`, `StoriesController`, `SecurityHeadersMiddleware`)
- **Methods**: PascalCase (e.g., `SaveChangesAsync`, `InvokeAsync`, `CreateAsync`)
- **Private Fields**: camelCase with underscore prefix (e.g., `_context`, `_httpContextAccessor`, `_sanitizer`)
- **Local Variables**: camelCase (e.g., `connectionString`, `auditEntries`, `cropper`)
- **Parameters**: camelCase (e.g., `options`, `context`, `cancellationToken`)
- **Constants**: PascalCase for readonly fields, UPPER_CASE for JavaScript constants
- **Interfaces**: PascalCase with 'I' prefix (e.g., `IAuditLogger`, `IFileStorageService`, `IHtmlSanitizerService`)

### Documentation Standards
- **XML Comments**: Not heavily used; code is self-documenting through clear naming
- **Inline Comments**: Used sparingly for complex logic or non-obvious behavior
- **Comment Style**: Single-line comments with `//` for C#, JavaScript uses both `//` and block comments for sections
- **TODO Comments**: Not present in analyzed files; issues tracked externally

## Architectural Patterns

### Dependency Injection Pattern
All services and dependencies are injected via constructor injection:

```csharp
public class StoriesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IHtmlSanitizerService _sanitizer;

    public StoriesController(ApplicationDbContext context, IHtmlSanitizerService sanitizer)
    {
        _context = context;
        _sanitizer = sanitizer;
    }
}
```

**Key Principles:**
- Store injected dependencies in private readonly fields with underscore prefix
- Never use service locator pattern or static dependencies
- Register services in Program.cs with appropriate lifetime (Scoped, Singleton, Transient)

### Service Registration Pattern
Services are registered in Program.cs using fluent configuration:

```csharp
builder.Services.AddScoped<IAuditLogger, AuditLogger>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IHtmlSanitizerService, HtmlSanitizerService>();
builder.Services.AddHostedService<AuditRetentionService>();
builder.Services.AddHostedService<BroadcastSchedulerService>();
```

**Lifetime Guidelines:**
- **Scoped**: DbContext, request-specific services (most common)
- **Singleton**: Background services, configuration
- **Transient**: Stateless utility services

### Repository Pattern via DbContext
Entity Framework DbContext serves as the Unit of Work and Repository:

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Story> Stories { get; set; }
    public DbSet<Broadcast> Broadcasts { get; set; }
    public DbSet<Theme> Themes { get; set; }
    public DbSet<Series> Series { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ScheduledBroadcast> ScheduledBroadcasts { get; set; }
}
```

**Usage Pattern:**
- Access entities through DbSet properties
- Use LINQ for queries with Include for eager loading
- Call SaveChangesAsync to persist changes
- No separate repository classes; DbContext is sufficient

### Middleware Pattern
Custom middleware follows standard ASP.NET Core middleware pattern:

```csharp
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Add headers before calling next middleware
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        
        await _next(context);
    }
}
```

**Registration:**
```csharp
app.UseMiddleware<SecurityHeadersMiddleware>();
```

### Audit Trail Pattern
Automatic change tracking implemented in DbContext.SaveChangesAsync:

```csharp
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    ChangeTracker.DetectChanges();
    var auditEntries = new List<AuditEntry>();

    foreach (var entry in ChangeTracker.Entries()
        .Where(e => e.State == EntityState.Added || 
                    e.State == EntityState.Modified || 
                    e.State == EntityState.Deleted))
    {
        if (entry.Entity is AuditLog) continue;
        
        var auditEntry = new AuditEntry(entry)
        {
            TableName = entry.Metadata.GetTableName(),
            Action = entry.State.ToString()
        };
        
        // Capture key values, old values, new values
        auditEntries.Add(auditEntry);
    }

    var result = await base.SaveChangesAsync(cancellationToken);
    
    // Create AuditLog entries after successful save
    // ...
}
```

**Key Principles:**
- Audit all entity changes except AuditLog itself
- Capture user context from HttpContext
- Store correlation IDs for request tracing
- Serialize values as JSON for storage

## Controller Patterns

### Area-Based Controllers
Admin functionality isolated in Admin area with authorization:

```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class StoriesController : Controller
{
    // Controller implementation
}
```

### Action Method Patterns
Standard CRUD operations follow consistent patterns:

**GET Actions:**
```csharp
public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
{
    var query = _context.Stories
        .Include(s => s.Themes)
        .OrderByDescending(s => s.PublishDate);
    
    var model = await PaginatedList<Story>.CreateAsync(query, page, pageSize);
    return View(model);
}
```

**POST Actions with Validation:**
```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(StoryViewModel vm)
{
    if (ModelState.IsValid)
    {
        var story = new Story
        {
            Title = _sanitizer.Sanitize(vm.Title ?? ""),
            // Map other properties
        };
        
        _context.Stories.Add(story);
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    
    // Reload reference data if validation failed
    vm.AvailableThemes = await _context.Themes.ToListAsync();
    return View(vm);
}
```

**Key Principles:**
- Always use async/await for database operations
- Include ValidateAntiForgeryToken on POST actions
- Sanitize user input before saving to database
- Reload reference data when returning view after validation failure
- Use nameof() for action names in redirects

### Entity Framework Usage Patterns

**Eager Loading:**
```csharp
var story = await _context.Stories
    .Include(s => s.Themes)
    .Include(s => s.Broadcasts)
    .FirstOrDefaultAsync(s => s.Id == id);
```

**Many-to-Many Relationships:**
```csharp
// Clear and rebuild relationships
story.Themes.Clear();
if (vm.SelectedThemeIds != null && vm.SelectedThemeIds.Any())
{
    var selectedThemes = await _context.Themes
        .Where(t => vm.SelectedThemeIds.Contains(t.ThemeId))
        .ToListAsync();
    foreach (var theme in selectedThemes)
        story.Themes.Add(theme);
}
```

**Null Checking:**
```csharp
var story = await _context.Stories.FindAsync(id);
if (story == null) return NotFound();
```

## JavaScript Patterns

### Module Pattern with IIFE
JavaScript code wrapped in Immediately Invoked Function Expressions:

```javascript
(() => {
    let cropper = null;
    let currentFile = null;
    const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
    
    function initCropModal() {
        // Implementation
    }
    
    document.addEventListener('DOMContentLoaded', () => {
        initCropModal();
    });
})();
```

**Key Principles:**
- Encapsulate all code in IIFE to avoid global namespace pollution
- Use let/const instead of var
- Store singleton instances at module level
- Use optional chaining (?.) for safe property access

### Event Handler Management
Prevent duplicate event handlers by removing before adding:

```javascript
// Store handler reference on element
saveBtn.removeEventListener('click', saveBtn._cropperHandler || (() => { }));
saveBtn._cropperHandler = async function () {
    // Handler implementation
};
saveBtn.addEventListener('click', saveBtn._cropperHandler);
```

**Alternative Pattern - Clone and Replace:**
```javascript
const newBrowseBtn = browseBtn.cloneNode(true);
browseBtn.parentNode.replaceChild(newBrowseBtn, browseBtn);
newBrowseBtn.addEventListener('click', handler);
```

### Async/Await for AJAX
Modern async/await pattern for fetch API:

```javascript
try {
    const res = await fetch('/admin/upload/file', {
        method: 'POST',
        body: form,
        credentials: 'same-origin'
    });
    const data = await res.json();
    if (!res.ok || data.error) {
        alert(data.error || 'Upload failed');
        return;
    }
    // Handle success
} catch (err) {
    console.error(err);
    alert('Upload failed');
}
```

### DOM Manipulation Patterns
Query selectors with fallback handling:

```javascript
const preview = findPreviewForInput(currentImageInput);
if (preview) {
    preview.innerHTML = `<img src="${data.url}" class="img-fluid rounded" />`;
}
```

**Closest() for Parent Traversal:**
```javascript
const parentBlock = zone.closest('.mb-3');
const imageUrlInput = parentBlock?.querySelector('input[name="ImageUrl"]');
```

## Security Practices

### Input Sanitization
All user-provided HTML content sanitized before storage:

```csharp
story.Title = _sanitizer.Sanitize(vm.Title ?? "");
story.Synopsis = _sanitizer.Sanitize(vm.Synopsis ?? "");
story.FullText = _sanitizer.Sanitize(vm.FullText ?? "");
```

**Pattern:**
- Sanitize on input (before saving to database)
- Use null-coalescing operator to handle nulls
- Apply to all user-generated content fields

### CSRF Protection
Anti-forgery tokens required on all POST actions:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(StoryViewModel vm)
```

**JavaScript AJAX:**
```javascript
const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
form.append('__RequestVerificationToken', token);
```

### Security Headers
Comprehensive security headers applied via middleware:

```csharp
context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
context.Response.Headers.Add("X-Frame-Options", "DENY");
context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; ...");
```

### Authorization Patterns
Role-based authorization on controllers and actions:

```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class StoriesController : Controller
```

## Configuration Patterns

### Environment-Specific Configuration
Different behavior based on environment:

```csharp
if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionString)
               .EnableSensitiveDataLogging());
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}
```

### Connection String Handling
Database provider selection based on connection string:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (builder.Environment.IsDevelopment() && connectionString?.EndsWith(".db") == true)
{
    // SQLite for development
}
else
{
    // SQL Server for production
}
```

### Identity Configuration
Comprehensive password and lockout policies:

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 12;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.User.RequireUniqueEmail = true;
})
```

## Error Handling Patterns

### Null Checking
Consistent null checking with early returns:

```csharp
var story = await _context.Stories.FindAsync(id);
if (story == null) return NotFound();
```

### Try-Catch for Critical Operations
Exception handling for database migrations:

```csharp
try
{
    context.Database.Migrate();
}
catch (Exception ex)
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred while migrating the database.");
    throw;
}
```

### JavaScript Error Handling
Try-catch with user-friendly error messages:

```javascript
try {
    const res = await fetch(url, options);
    // Handle response
} catch (err) {
    console.error(err);
    alert('Upload failed');
}
```

## Common Code Idioms

### Null-Coalescing Operator
Frequent use of ?? for null handling:

```csharp
story.Title = _sanitizer.Sanitize(vm.Title ?? "");
var userName = context.Principal?.Identity?.Name;
```

### Optional Chaining (JavaScript)
Safe property access with optional chaining:

```javascript
const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
const file = e.dataTransfer?.files?.[0];
```

### LINQ Method Chaining
Fluent LINQ queries for data access:

```csharp
var stories = _context.Stories
    .Include(s => s.Themes)
    .Include(s => s.Broadcasts)
    .OrderByDescending(s => s.PublishDate);
```

### Async/Await Everywhere
Consistent async/await usage for I/O operations:

```csharp
public async Task<IActionResult> Index()
{
    var model = await _context.Stories.ToListAsync();
    return View(model);
}
```

## Testing Considerations

### Testable Design
- Interface-based services enable mocking
- Dependency injection facilitates unit testing
- Controllers have minimal logic; business logic in services
- DbContext can be mocked or use in-memory database

### Partial Program Class
Program.cs includes partial class for testing:

```csharp
namespace TWS.Web
{
    public partial class Program { }
}
```

This enables integration tests to reference the application entry point.

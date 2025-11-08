using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TWS.Web.Data;
using TWS.Web.Middleware;
using TWS.Web.Models;
using TWS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var mvcBuilder = builder.Services.AddRazorPages();

if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
}

// Add services to the container.
// Configure database provider based on environment
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (builder.Environment.IsDevelopment() && connectionString?.Contains(".db") == true)
{
    // Use SQLite for development
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
}
else
{
    // Use SQL Server for production
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
}
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 12;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events = new Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationEvents
    {
        OnSigningIn = async context =>
        {
            var audit = context.HttpContext.RequestServices.GetRequiredService<IAuditLogger>();
            var userName = context.Principal?.Identity?.Name;
            await audit.LogAsync(action: "LoginSuccess", details: $"User {userName} logged in successfully.");
        },
        OnValidatePrincipal = context => Task.CompletedTask
    };
});

builder.Services.AddControllersWithViews();

builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.AreaViewLocationFormats.Add("/Areas/{2}/Views/Shared/{0}.cshtml");
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<IAuditLogger, AuditLogger>();
builder.Services.AddHostedService<AuditRetentionService>();
builder.Services.AddHostedService<BroadcastSchedulerService>();

builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IHtmlSanitizerService, HtmlSanitizerService>();

// Editor Mode services
builder.Services.AddScoped<IContentSanitizer, ContentSanitizer>();
builder.Services.AddScoped<ISiteContentService, SiteContentService>();
builder.Services.AddScoped<IProposalService, ProposalService>();

var app = builder.Build();

// Seed roles, users, staff, and testimonials
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Create roles
        string[] roles = { "Admin", "Editor" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (roleResult.Succeeded)
                    logger.LogInformation($"Role '{role}' created successfully.");
                else
                    logger.LogError($"Failed to create role '{role}': {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
            }
        }
        
        // Create admin user
        var adminEmail = "admin@twstory.org";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "TWStoryAdmin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation($"Admin user '{adminEmail}' created successfully.");
            }
            else
            {
                logger.LogError($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
            logger.LogInformation($"Admin role added to existing user '{adminEmail}'.");
        }
        
        // Create editor user
        var editorEmail = "editor@twstory.org";
        var editorUser = await userManager.FindByEmailAsync(editorEmail);
        if (editorUser == null)
        {
            editorUser = new ApplicationUser
            {
                UserName = editorEmail,
                Email = editorEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(editorUser, "TWStoryEditor123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(editorUser, "Editor");
                logger.LogInformation($"Editor user '{editorEmail}' created successfully.");
            }
            else
            {
                logger.LogError($"Failed to create editor user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else if (!await userManager.IsInRoleAsync(editorUser, "Editor"))
        {
            await userManager.AddToRoleAsync(editorUser, "Editor");
            logger.LogInformation($"Editor role added to existing user '{editorEmail}'.");
        }

        // Seed staff members
        if (!context.StaffMembers.Any())
        {
            var staff = new[]
            {
                new StaffMember { Name = "Barbara Steiner", Role = "Executive Director, Story Researcher and Writer, and Dramatic Reader", DisplayOrder = 0 },
                new StaffMember { Name = "Barb Wuertz", Role = "Curriculum Director and Writer", DisplayOrder = 1 },
                new StaffMember { Name = "Nathan Thomas", Role = "Recorder and Dramatic Reader", DisplayOrder = 2 },
                new StaffMember { Name = "Todd Warren", Role = "Dramatic Reader", DisplayOrder = 3 },
                new StaffMember { Name = "Tomas Tellez", Role = "Illustrator", DisplayOrder = 4 },
                new StaffMember { Name = "Katherine Warren", Role = "Reader and Commenter", DisplayOrder = 5 },
                new StaffMember { Name = "Scott Thomas", Role = "Spanish Translator and Dramatic Reader", DisplayOrder = 6 },
                new StaffMember { Name = "Elizabeth Steiner", Role = "Story Adviser", DisplayOrder = 7 },
                new StaffMember { Name = "Elizabeth Duncan", Role = "Administrative Assistant", DisplayOrder = 8 },
                new StaffMember { Name = "Silvia Lainez", Role = "Bookkeeper", DisplayOrder = 9 }
            };
            context.StaffMembers.AddRange(staff);
            context.SaveChanges();
            logger.LogInformation("Staff members seeded successfully.");
        }

        // Seed testimonials
        if (!context.Testimonials.Any())
        {
            var testimonials = new[]
            {
                new Testimonial { Quote = "This Week's Story has transformed how we teach history in our classroom.", Author = "Teacher, Ohio", DisplayOrder = 0 }
            };
            context.Testimonials.AddRange(testimonials);
            context.SaveChanges();
            logger.LogInformation("Testimonials seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during seeding.");
    }
}

// Apply database migrations on startup in production
if (!app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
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
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<RequestCorrelationMiddleware>();
app.UseHttpsRedirection();
app.UseMiddleware<TWS.Web.Middleware.SecurityHeadersMiddleware>();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();


namespace TWS.Web
{
    public partial class Program { }
}


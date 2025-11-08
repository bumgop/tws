# Project Structure

## Directory Organization

### Root Level
```
TWS_WebApp/
├── TWS.Web/              # Main web application project
├── TWS.DataMigration/    # Database migration utility
├── TWS.Web.Tests/        # Unit and integration tests
├── scripts/              # PowerShell deployment and build scripts
├── .amazonq/             # Amazon Q configuration and rules
├── .devcontainer/        # Development container configuration
└── docker-compose files  # Docker orchestration
```

### TWS.Web Application Structure
```
TWS.Web/
├── Areas/
│   ├── Admin/           # Administrative area with controllers and views
│   │   ├── Controllers/ # Admin-specific controllers (Stories, Themes, Series, Upload, Audit)
│   │   └── Views/       # Admin-specific Razor views
│   └── Identity/        # ASP.NET Core Identity customization
├── Controllers/         # Public-facing controllers
│   ├── HomeController.cs
│   ├── ArchiveController.cs
│   ├── DonateController.cs
│   └── ProgramsController.cs
├── Data/
│   ├── ApplicationDbContext.cs  # EF Core DbContext
│   └── Migrations/              # Database migration files
├── Helpers/             # Utility classes and extensions
│   ├── HtmlHelperExtensions.cs
│   └── ThemeHelper.cs
├── Middleware/          # Custom middleware components
│   ├── SecurityHeadersMiddleware.cs
│   └── RequestCorrelationMiddleware.cs
├── Models/              # Domain models and entities
│   ├── Story.cs
│   ├── Theme.cs
│   ├── Series.cs
│   ├── Broadcast.cs
│   ├── ScheduledBroadcast.cs
│   ├── ApplicationUser.cs
│   ├── AuditLog.cs
│   └── PaginatedList.cs
├── Services/            # Business logic services
│   ├── IAuditLogger.cs / AuditLogger.cs
│   ├── IFileStorageService.cs / LocalFileStorageService.cs
│   ├── IHtmlSanitizerService.cs / HtmlSanitizerService.cs
│   ├── BroadcastSchedulerService.cs
│   └── AuditRetentionService.cs
├── TagHelpers/          # Custom tag helpers
│   └── IconTagHelper.cs
├── ViewModels/          # View-specific data transfer objects
│   ├── HomeViewModel.cs
│   └── EventViewModel.cs
├── Views/               # Razor view templates
│   ├── Home/
│   ├── Archive/
│   ├── Programs/
│   ├── Donate/
│   └── Shared/          # Shared layouts and partials
├── wwwroot/             # Static files
│   ├── css/             # Compiled CSS
│   ├── js/              # JavaScript files
│   ├── img/             # Static images
│   ├── lib/             # Third-party libraries
│   ├── fonts/           # Web fonts
│   └── uploads/         # User-uploaded files (images, audio)
├── scss/                # SASS source files
├── Program.cs           # Application entry point and configuration
└── appsettings.json     # Configuration files
```

## Core Components

### Presentation Layer
- **Controllers**: Handle HTTP requests and orchestrate responses
  - Public controllers: Home, Archive, Programs, Donate
  - Admin controllers: Stories, Themes, Series, Upload, Audit, Broadcasts
- **Views**: Razor templates for HTML rendering
- **ViewModels**: Data transfer objects for view-specific data
- **TagHelpers**: Custom HTML tag helpers for reusable UI components

### Business Layer
- **Services**: Encapsulate business logic and cross-cutting concerns
  - AuditLogger: Tracks all data changes and user actions
  - FileStorageService: Manages file uploads and storage
  - HtmlSanitizerService: Sanitizes user-provided HTML content
  - BroadcastSchedulerService: Background service for scheduled publishing
  - AuditRetentionService: Background service for data cleanup
- **Middleware**: Request pipeline components
  - SecurityHeadersMiddleware: Adds security headers to responses
  - RequestCorrelationMiddleware: Tracks requests with correlation IDs

### Data Layer
- **ApplicationDbContext**: Entity Framework Core DbContext
  - Manages database connections and change tracking
  - Implements automatic audit logging in SaveChangesAsync
- **Models**: Domain entities representing database tables
  - Story, Theme, Series, Broadcast, ScheduledBroadcast
  - ApplicationUser (extends IdentityUser)
  - AuditLog
- **Migrations**: Database schema version control

## Architectural Patterns

### MVC Pattern
- Clear separation between Models, Views, and Controllers
- Controllers handle routing and orchestration
- Views handle presentation logic
- Models represent domain data

### Repository Pattern (via DbContext)
- ApplicationDbContext acts as Unit of Work
- DbSet properties serve as repositories
- Entity Framework abstracts data access

### Service Layer Pattern
- Business logic encapsulated in service classes
- Dependency injection for loose coupling
- Interface-based design for testability

### Area-Based Organization
- Admin functionality isolated in Admin area
- Identity functionality in Identity area
- Public functionality in root Controllers

### Background Service Pattern
- Hosted services for long-running tasks
- BroadcastSchedulerService runs every 60 seconds
- AuditRetentionService runs daily at midnight

### Middleware Pipeline
- Custom middleware for cross-cutting concerns
- Security headers applied to all responses
- Request correlation for distributed tracing
- Authentication and authorization in pipeline

## Key Relationships

### Data Flow
1. HTTP Request → Middleware Pipeline → Controller
2. Controller → Service Layer → Data Layer
3. Data Layer → Database (SQLite/SQL Server)
4. Controller → ViewModel → View → HTTP Response

### Dependency Injection
- Services registered in Program.cs
- Controllers receive dependencies via constructor injection
- Scoped lifetime for DbContext and request-specific services
- Singleton lifetime for background services

### Authentication Flow
1. User submits credentials → Identity system
2. Identity validates → Creates authentication cookie
3. Cookie authentication events → Audit logging
4. Subsequent requests → Cookie validation → Authorization

### File Upload Flow
1. Admin uploads file → UploadController
2. Validation (type, size, magic bytes) → FileStorageService
3. File saved to wwwroot/uploads → Public URL returned
4. URL stored in database → Associated with Story

### Scheduled Publishing Flow
1. Admin creates story with schedule → ScheduledBroadcast created
2. BroadcastSchedulerService checks every 60 seconds
3. Due broadcasts → IsPublished flag set to true
4. Story becomes visible in public archive

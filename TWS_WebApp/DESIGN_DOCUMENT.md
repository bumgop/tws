# TWS Web Application Design Document

## System Architecture Overview

### High-Level Architecture
```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Presentation  │    │    Business     │    │      Data       │
│      Layer      │◄──►│     Layer       │◄──►│     Layer       │
└─────────────────┘    └─────────────────┘    └─────────────────┘
│                      │                      │                 │
│ • Controllers        │ • Services           │ • DbContext     │
│ • Views              │ • Middleware         │ • Models        │
│ • ViewModels         │ • Background Tasks   │ • SQLite DB     │
│ • TagHelpers         │ • Validation         │ • Migrations    │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

### Technology Stack
- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQLite with Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Bootstrap 5, SASS, JavaScript
- **Testing**: xUnit, Moq
- **Deployment**: Docker

## Domain Model Class Diagram

```mermaid
classDiagram
    class Story {
        +int Id
        +string Title
        +DateTime PublishDate
        +string Synopsis
        +string ImageUrl
        +string AudioUrl
        +string FullText
        +int? SeriesId
        +int? SeriesOrder
        +bool IsSeriesFinale
        +ICollection~Theme~ Themes
        +ICollection~Broadcast~ Broadcasts
        +Series Series
    }

    class Theme {
        +int ThemeId
        +string Name
        +ThemeType Type
        +ICollection~Story~ Stories
    }

    class ThemeType {
        <<enumeration>>
        General
        TimePeriod
        Character
    }

    class Broadcast {
        +int BroadcastId
        +DateTime BroadcastDate
        +bool IsRepeat
        +int StoryId
        +Story Story
    }

    class Series {
        +int SeriesId
        +string Name
        +string Description
        +ICollection~Story~ Stories
    }

    class ScheduledBroadcast {
        +int Id
        +int StoryId
        +DateTime ScheduledDateTime
        +bool IsPublished
        +Story Story
    }

    class ApplicationUser {
        +string Id
        +string UserName
        +string Email
        +bool EmailConfirmed
    }

    class AuditLog {
        +int Id
        +string UserId
        +string Username
        +string Action
        +string TableName
        +string KeyValues
        +string OldValues
        +string NewValues
        +string Details
        +DateTime TimestampUtc
        +string IpAddress
        +string UserAgent
        +string CorrelationId
    }

    %% Relationships (UML style)
    Story "1" -- "*" Theme : has
    Story "1" -- "*" Broadcast : has
    Story "*" -- "1" Series : belongs to
    Story "1" -- "1" ScheduledBroadcast : schedules
    Theme "*" -- "1" ThemeType : categorizes
```

## Service Layer Architecture

```mermaid
classDiagram
    class IAuditLogger {
        <<interface>>
        +LogAsync(action, details, tableName, keyValues, oldValues, newValues) Task
    }

    class AuditLogger {
        -ApplicationDbContext _context
        -IHttpContextAccessor _httpContextAccessor
        +LogAsync(action, details, tableName, keyValues, oldValues, newValues) Task
    }

    class IFileStorageService {
        <<interface>>
        +SaveFileAsync(fileStream, fileName, contentType, subfolder) Task~string~
        +DeleteFileAsync(publicUrl) Task~bool~
    }

    class LocalFileStorageService {
        -IWebHostEnvironment _environment
        +SaveFileAsync(fileStream, fileName, contentType, subfolder) Task~string~
        +DeleteFileAsync(publicUrl) Task~bool~
    }

    class IHtmlSanitizerService {
        <<interface>>
        +Sanitize(html) string
    }

    class HtmlSanitizerService {
        +Sanitize(html) string
    }

    class BroadcastSchedulerService {
        -IServiceProvider _serviceProvider
        -ILogger _logger
        +StartAsync(cancellationToken) Task
        +StopAsync(cancellationToken) Task
        -ExecuteAsync(stoppingToken) Task
    }

    class AuditRetentionService {
        -IServiceProvider _serviceProvider
        -ILogger _logger
        +StartAsync(cancellationToken) Task
        +StopAsync(cancellationToken) Task
        -ExecuteAsync(stoppingToken) Task
    }

    IAuditLogger <|.. AuditLogger
    IFileStorageService <|.. LocalFileStorageService
    IHtmlSanitizerService <|.. HtmlSanitizerService
```

## Controller Architecture

```mermaid
classDiagram
    class HomeController {
        -ILogger _logger
        -ApplicationDbContext _context
        +Index() Task~IActionResult~
        +AboutUs() IActionResult
        +Programs() IActionResult
        +Donations() IActionResult
        +Error() IActionResult
    }

    class ArchiveController {
        -ApplicationDbContext _context
        -ILogger _logger
        +Index(page, pageSize, themes, query) Task~IActionResult~
        +GetThemeCounts(selectedThemes) Task~IActionResult~
        +Story(id) Task~IActionResult~
    }

    class StoriesController {
        <<Admin Area>>
        -ApplicationDbContext _context
        +Index(page, themePage, seriesPage, pageSize) Task~IActionResult~
        +Create() Task~IActionResult~
        +Create(vm, schedule) Task~IActionResult~
        +Edit(id) Task~IActionResult~
        +Edit(id, vm) Task~IActionResult~
        +Delete(id) Task~IActionResult~
        +DeleteConfirmed(id) Task~IActionResult~
    }

    class ThemesController {
        <<Admin Area>>
        -ApplicationDbContext _context
        +CreateAjax(theme) Task~IActionResult~
        +Create(theme) Task~IActionResult~
        +Edit(theme) Task~IActionResult~
        +GetThemeStories(id) Task~IActionResult~
        +Delete(id, removeFromStories) Task~IActionResult~
    }

    class UploadController {
        <<Admin Area>>
        -IFileStorageService _fileStorage
        -IAuditLogger _auditLogger
        +UploadFile(file, type) Task~IActionResult~
        -ValidateImageFile(file) bool
        -ValidateAudioFile(file) bool
    }
```

## Data Access Layer

```mermaid
classDiagram
    class ApplicationDbContext {
        -IHttpContextAccessor _httpContextAccessor
        +DbSet~Story~ Stories
        +DbSet~Broadcast~ Broadcasts
        +DbSet~Theme~ Themes
        +DbSet~Series~ Series
        +DbSet~AuditLog~ AuditLogs
        +DbSet~ScheduledBroadcast~ ScheduledBroadcasts
        +SaveChangesAsync(cancellationToken) Task~int~
        #OnModelCreating(modelBuilder) void
        -AuditEntry
    }

    class PaginatedList~T~ {
        +List~T~ Items
        +int PageIndex
        +int TotalPages
        +bool HasPreviousPage
        +bool HasNextPage
        +CreateAsync(source, pageIndex, pageSize) Task~PaginatedList~T~~
    }

    ApplicationDbContext --|> IdentityDbContext
    ApplicationDbContext ..> AuditEntry : creates
```

## Security Architecture

```mermaid
graph TD
    A[HTTP Request] --> B[Security Headers Middleware]
    B --> C[Request Correlation Middleware]
    C --> D[Authentication Middleware]
    D --> E[Authorization Middleware]
    E --> F[Controller Action]
    F --> G[HTML Sanitizer Service]
    F --> H[File Upload Validation]
    F --> I[Audit Logger]
    I --> J[Database]
    
    K[XSS Protection] --> G
    L[File Type Validation] --> H
    M[Size Limits] --> H
    N[Magic Byte Validation] --> H
```

## Background Services Flow

```mermaid
sequenceDiagram
    participant Timer as Background Timer
    participant BS as BroadcastSchedulerService
    participant DB as Database
    participant AL as AuditLogger
    participant ARS as AuditRetentionService

    Timer->>BS: Every 60 seconds
    BS->>DB: Query ScheduledBroadcasts (due)
    DB-->>BS: Return due broadcasts
    BS->>DB: Update IsPublished = true
    BS->>AL: Log broadcast published
    
    Timer->>ARS: Daily at midnight
    ARS->>DB: Delete AuditLogs > 90 days
    ARS->>AL: Log retention cleanup
```

## Request Processing Flow

```mermaid
graph TD
    A[User Request] --> B{Public or Admin?}
    B -->|Public| C[HomeController/ArchiveController]
    B -->|Admin| D[Admin Area Controllers]
    D --> E{Authenticated?}
    E -->|No| F[Redirect to Login]
    E -->|Yes| G{Authorized?}
    G -->|No| H[Access Denied]
    G -->|Yes| I[Process Request]
    C --> I
    I --> J[Query Database]
    J --> K[Apply Business Logic]
    K --> L[Return View/JSON]
    L --> M[Audit Log Entry]
    M --> N[Response to User]
```

## Database Schema Design

```mermaid
erDiagram
    Stories {
        int Id PK
        string Title
        datetime PublishDate
        string Synopsis
        string ImageUrl
        string AudioUrl
        string FullText
        int SeriesId FK
        int SeriesOrder
        bool IsSeriesFinale
    }

    Themes {
        int ThemeId PK
        string Name
        int Type
    }

    Series {
        int SeriesId PK
        string Name
        string Description
    }

    Broadcasts {
        int BroadcastId PK
        datetime BroadcastDate
        bool IsRepeat
        int StoryId FK
    }

    ScheduledBroadcasts {
        int Id PK
        int StoryId FK
        datetime ScheduledDateTime
        bool IsPublished
    }

    StoryTheme {
        int StoryId FK
        int ThemeId FK
    }

    AuditLogs {
        int Id PK
        string UserId
        string Username
        string Action
        string TableName
        string KeyValues
        string OldValues
        string NewValues
        datetime TimestampUtc
        string IpAddress
        string UserAgent
        string CorrelationId
    }

    AspNetUsers {
        string Id PK
        string UserName
        string Email
        bool EmailConfirmed
    }

    Stories ||--o{ StoryTheme : has
    Themes ||--o{ StoryTheme : has
    Stories ||--o{ Broadcasts : has
    Stories }o--|| Series : belongs_to
    Stories ||--o| ScheduledBroadcasts : has
```

## Key Design Patterns

### Repository Pattern (via DbContext)
- `ApplicationDbContext` serves as Unit of Work
- DbSet properties act as repositories
- Entity Framework handles data access abstraction

### Service Layer Pattern
- Business logic separated into services
- Dependency injection for loose coupling
- Interface-based design for testability

### MVC Pattern
- Clear separation of concerns
- Controllers handle HTTP requests
- Views handle presentation
- Models represent data

### Background Service Pattern
- `BroadcastSchedulerService` for scheduled publishing
- `AuditRetentionService` for data cleanup
- Hosted services for long-running tasks

### Audit Trail Pattern
- Automatic change tracking in `SaveChangesAsync`
- Comprehensive audit logging
- Correlation IDs for request tracing

## Security Considerations

### Input Validation
- Data annotations on models
- HTML sanitization for user content
- File upload validation (type, size, magic bytes)

### Authentication & Authorization
- ASP.NET Core Identity integration
- Role-based authorization (Admin role)
- Secure cookie configuration

### Data Protection
- XSS prevention via HTML sanitization
- SQL injection prevention via Entity Framework
- Security headers middleware
- HTTPS enforcement

### Audit & Monitoring
- Comprehensive audit logging
- Request correlation tracking
- User activity monitoring
- Automatic data retention policies

This design document provides a comprehensive overview of the TWS Web Application architecture, including class relationships, data flow, security measures, and key design patterns implemented in the system.
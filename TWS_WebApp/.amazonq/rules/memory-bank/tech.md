# Technology Stack

## Core Technologies

### Backend Framework
- **ASP.NET Core 8.0**: Web application framework
- **C# 12**: Programming language with nullable reference types enabled
- **Entity Framework Core 9.0**: ORM for database access
- **ASP.NET Core Identity 8.0**: Authentication and authorization

### Database
- **SQLite 9.0**: Development database (file-based)
- **SQL Server**: Production database support
- **Entity Framework Core Migrations**: Schema version control

### Frontend Technologies
- **Razor Pages**: Server-side rendering
- **Bootstrap 5**: CSS framework for responsive design
- **SASS**: CSS preprocessor (compiled via npm)
- **JavaScript (ES6+)**: Client-side interactivity
- **jQuery**: DOM manipulation and AJAX
- **Cropper.js**: Image cropping functionality

### Security & Validation
- **HtmlSanitizer 8.1**: XSS protection for user-generated content
- **ASP.NET Core Data Protection**: Cookie encryption
- **Identity Password Policies**: Strong password requirements

### Development Tools
- **.NET SDK 8.0**: Build and runtime environment
- **Node.js & npm**: Frontend asset management
- **Docker**: Containerization for deployment
- **Visual Studio 2022**: Primary IDE

## NuGet Package Dependencies

### Core Packages
```xml
Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.19)
Microsoft.AspNetCore.Identity.UI (8.0.19)
Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation (8.0.19)
Microsoft.EntityFrameworkCore (9.0.9)
Microsoft.EntityFrameworkCore.Sqlite (9.0.8)
Microsoft.EntityFrameworkCore.SqlServer (9.0.9)
Microsoft.EntityFrameworkCore.Tools (9.0.8)
HtmlSanitizer (8.1.870)
```

### Development Packages
```xml
Microsoft.VisualStudio.Azure.Containers.Tools.Targets (1.22.1)
Microsoft.VisualStudio.Web.CodeGeneration.Design (8.0.7)
```

## NPM Dependencies

### Frontend Libraries (via libman.json)
- Bootstrap 5
- Bootstrap Icons
- jQuery
- Cropper.js

### Build Tools (package.json)
- SASS compiler for CSS preprocessing
- npm scripts for build automation

## Project Configuration

### Build Configuration
- **Target Framework**: net8.0
- **Nullable Reference Types**: Enabled
- **Implicit Usings**: Enabled
- **Docker Support**: Linux containers
- **User Secrets**: Enabled for development

### Database Configuration
- **Development**: SQLite with connection string ending in .db
- **Production**: SQL Server with migrations history table
- **Migration Assembly**: TWS.Web assembly
- **Sensitive Data Logging**: Enabled in development only

### Identity Configuration
```csharp
Password Requirements:
- Minimum length: 12 characters
- Require digit: Yes
- Require non-alphanumeric: Yes
- Require uppercase: Yes
- Require lowercase: Yes
- Lockout duration: 15 minutes
- Max failed attempts: 5
- Unique email required: Yes
```

### Application Cookie Settings
- Login path: /Identity/Account/Login
- Logout path: /Identity/Account/Logout
- Access denied path: /Identity/Account/AccessDenied
- Custom authentication events for audit logging

## Development Commands

### Database Management
```bash
# Apply migrations
dotnet ef database update

# Create new migration
dotnet ef migrations add <MigrationName>

# Remove last migration
dotnet ef migrations remove
```

### Build & Run
```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Run with watch (auto-reload)
dotnet watch run
```

### Frontend Build
```bash
# Install npm packages
npm install

# Build SASS to CSS
npm run build

# Watch SASS files for changes
npm run watch
```

### Docker Commands
```bash
# Build Docker image
docker-compose build

# Run containers
docker-compose up

# Stop containers
docker-compose down
```

### Testing
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Environment-Specific Behavior

### Development Environment
- Razor runtime compilation enabled
- SQLite database with sensitive data logging
- Detailed error pages
- No HSTS enforcement
- No automatic database migrations

### Production Environment
- Razor views precompiled
- SQL Server database
- Exception handler middleware
- HSTS enabled
- Automatic database migrations on startup
- HTTPS redirection enforced

## Service Registration

### Scoped Services
- ApplicationDbContext
- IAuditLogger / AuditLogger
- IFileStorageService / LocalFileStorageService
- IHtmlSanitizerService / HtmlSanitizerService
- IHttpContextAccessor

### Hosted Services (Background)
- AuditRetentionService (daily cleanup)
- BroadcastSchedulerService (60-second interval)

### Singleton Services
- ILogger instances
- Configuration services

## Middleware Pipeline Order
1. Exception Handler (production only)
2. HSTS (production only)
3. RequestCorrelationMiddleware
4. HTTPS Redirection
5. SecurityHeadersMiddleware
6. Static Files
7. Routing
8. Authentication
9. Authorization
10. Endpoint Execution

## File Storage Configuration
- Upload directory: wwwroot/uploads/
- Subdirectories: images/, audio/
- Allowed image types: .jpg, .jpeg, .png, .gif
- Allowed audio types: .mp3, .wav, .ogg
- Max file size: Configured in appsettings.json
- Magic byte validation for file type verification

## Logging Configuration
- Console logging in development
- Structured logging with correlation IDs
- Audit logs stored in database
- 90-day retention policy for audit logs

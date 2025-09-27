## Developer/Maintenance Setup Guide

### Prerequisites
- .NET 8.0 SDK
- Node.js (for frontend build tools)
- Visual Studio 2022 or VS Code
- Git

### Initial Setup
1. **Clone Repository**
   ```bash
   git clone <repository-url>
   cd TWS_WebApp
   ```

2. **Install Dependencies**
   ```bash
   # .NET packages
   dotnet restore
   
   # Node.js packages (in TWS.Web folder)
   cd TWS.Web
   npm install
   ```

3. **Database Setup**
   ```bash
   # Apply migrations
   dotnet ef database update
   ```

4. **Environment Configuration**
   - Set environment variables for admin credentials:
     - `ADMIN_EMAIL` (default: admin@example.com)
     - `ADMIN_PASSWORD` (default: TempAdmin123!)

### Running the Application

#### Development Mode
```bash
cd TWS.Web
dotnet run
```
- Runs on https://localhost:7001
- Hot reload enabled for Razor views
- SASS compilation automatic

#### Production Mode
```bash
cd TWS.Web
dotnet run --environment Production
```

#### Docker Deployment
```bash
docker-compose up -d
```

### Key Maintenance Tasks

#### Database Migrations
```bash
# Create new migration
dotnet ef migrations add <MigrationName>

# Apply migrations
dotnet ef database update
```

#### Frontend Assets
```bash
# Build CSS and copy assets
npm run build

# Watch for SASS changes
npm run watch
```

#### Testing
```bash
# Run all tests
cd TWS.Web.Tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### File Structure
- **TWS.Web/**: Main application
  - **Areas/Admin/**: Admin panel controllers/views
  - **Controllers/**: Public controllers
  - **Models/**: Data models
  - **Services/**: Business logic services
  - **wwwroot/**: Static files
- **TWS.Web.Tests/**: Test project

### Security Features
- XSS protection via HTML sanitization
- File upload validation
- Security headers middleware
- Admin role-based authorization
- Audit logging system


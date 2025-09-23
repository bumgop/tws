# TWS Web Application User Guides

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

---

## End User Guide

### Public Website Features

#### Homepage
- **Latest Story**: View the most recently broadcast story
- **Related Stories**: Discover stories with similar themes or from the same series
- **Navigation**: Access archive, programs, and donation pages

#### Story Archive
- **Browse Stories**: View all broadcast stories in chronological order
- **Search**: Find stories by title or content using the search box
- **Filter by Themes**: 
  - Click theme badges to filter stories
  - Multiple themes can be selected for refined results
  - Theme counters show available stories for each filter
- **Story Details**: Click any story to read full content with audio player

#### Theme Types
- **Character Themes**: Stories featuring specific historical figures
- **Time Period Themes**: Stories from particular historical eras  
- **General Themes**: Topical categories like wars, politics, culture

### Admin Panel Access

#### Login
1. Navigate to `/Identity/Account/Login`
2. Use admin credentials (default: admin@example.com / TempAdmin123!)
3. Access admin panel at `/Admin`

#### Story Management
- **Create Stories**: Add new stories with themes, series, and media
- **Edit Stories**: Modify existing story content and metadata
- **Schedule Broadcasts**: Set future publication dates
- **File Uploads**: Add images and audio files with automatic validation

#### Theme Management
- **Create Themes**: Add new character, time period, or general themes
- **Edit Themes**: Modify theme names and types
- **Delete Themes**: Remove unused themes or force removal from stories

#### Content Dashboard
- **Stories Overview**: Paginated list of all stories with broadcast status
- **Theme Management**: View and manage all themes with story counts
- **Series Management**: Organize stories into series with ordering

#### Reports & Monitoring
- **Audit Logs**: View system activity and user actions
- **Broadcast Schedule**: Monitor upcoming scheduled publications
- **User Management**: Manage admin accounts and permissions

### User Experience Features

#### Responsive Design
- Mobile-friendly interface
- Touch-optimized navigation
- Adaptive layouts for all screen sizes

#### Accessibility
- Screen reader compatible
- Keyboard navigation support
- High contrast theme options
- Alt text for all images

#### Performance
- Fast page loading with optimized assets
- Progressive enhancement
- Cached static content
- Efficient database queries

### Troubleshooting

#### Common Issues
- **Stories not appearing**: Check if they have been broadcast (scheduled publication date passed)
- **Search not working**: Verify full-text search index is built
- **Admin access denied**: Confirm user has Admin role assigned
- **File uploads failing**: Check file size limits and allowed formats

#### Browser Support
- Chrome 90+
- Firefox 88+
- Safari 14+
- Edge 90+

### Support
For technical issues or questions about content management, contact the system administrator.
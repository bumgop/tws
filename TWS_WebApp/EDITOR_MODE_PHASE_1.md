# Editor Mode - Phase 1: Data & Model Strategy

## Storage Model Overview

The Editor Mode system uses a three-table architecture to separate published content, pending proposals, and historical changes.

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│   SiteContent   │     │ ProposedSiteEdit │     │ SiteContentLog  │
│   (Published)   │     │   (Pending)      │     │   (History)     │
└─────────────────┘     └──────────────────┘     └─────────────────┘
        │                        │                         │
        │                        │                         │
        ▼                        ▼                         ▼
   Live content          Awaiting approval          Audit trail
   Cached in memory      No caching                 Archived after 90d
```

---

## Table Schemas

### 1. SiteContent (Published Content Store)

**Purpose**: Single source of truth for all live, approved content displayed on the website.

```csharp
public class SiteContent
{
    public int Id { get; set; }                      // Primary key
    
    [Required, MaxLength(100)]
    public string Page { get; set; }                 // e.g., "Home", "AboutUs", "Donate"
    
    [Required, MaxLength(100)]
    public string ElementKey { get; set; }           // e.g., "hero_title", "mission_text"
    
    [Required]
    public ContentType ContentType { get; set; }     // Enum: PlainText, RichText, List, ImageUrl
    
    [Required]
    public string Content { get; set; }              // Actual content (no max length at DB level)
    
    public int MaxLength { get; set; }               // Character limit for this element
    
    public DateTime LastModified { get; set; }       // UTC timestamp
    
    [MaxLength(450)]
    public string? ModifiedBy { get; set; }          // User ID who last approved change
    
    public int Version { get; set; }                 // Increments on each approval
}

public enum ContentType
{
    PlainText = 0,    // No HTML, line breaks preserved
    RichText = 1,     // HTML subset: <p>, <strong>, <em>, <br>
    List = 2,         // HTML subset: <ul>, <ol>, <li>
    ImageUrl = 3      // URL validation only
}
```

**Constraints**:
- Unique index on `(Page, ElementKey)` - prevents duplicate entries
- Index on `Page` for efficient page-level queries
- Index on `LastModified` for recent changes queries

**Seeding Strategy**:
- Migration seeds all 78 elements from Phase 0 inventory
- Initial `Content` values match current hardcoded text
- Initial `ModifiedBy` set to system user
- Initial `Version` set to 1

---

### 2. ProposedSiteEdit (Pending Changes Store)

**Purpose**: Temporary storage for proposed changes awaiting admin approval.

```csharp
public class ProposedSiteEdit
{
    public int Id { get; set; }                      // Primary key
    
    [Required, MaxLength(100)]
    public string Page { get; set; }                 // Matches SiteContent.Page
    
    [Required, MaxLength(100)]
    public string ElementKey { get; set; }           // Matches SiteContent.ElementKey
    
    [Required]
    public string ProposedContent { get; set; }      // New content (not yet live)
    
    [Required, MaxLength(450)]
    public string SubmittedBy { get; set; }          // User ID of proposer
    
    [MaxLength(256)]
    public string SubmittedByName { get; set; }      // Username for display
    
    public DateTime SubmittedAt { get; set; }        // UTC timestamp
    
    [Required]
    public ProposalStatus Status { get; set; }       // Enum: Pending, Approved, Rejected
    
    [MaxLength(450)]
    public string? ReviewedBy { get; set; }          // User ID of reviewer (null if pending)
    
    [MaxLength(256)]
    public string? ReviewedByName { get; set; }      // Username for display
    
    public DateTime? ReviewedAt { get; set; }        // UTC timestamp (null if pending)
    
    [MaxLength(1000)]
    public string? ReviewNotes { get; set; }         // Optional feedback on rejection
    
    // Navigation property for comparison
    public int SiteContentId { get; set; }           // FK to SiteContent
    public SiteContent? SiteContent { get; set; }    // Original content for comparison
}

public enum ProposalStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
```

**Constraints**:
- Foreign key `SiteContentId` references `SiteContent.Id` with cascade delete
- Index on `Status` for filtering pending/approved/rejected
- Index on `SubmittedBy` for user-specific queries
- Index on `SubmittedAt` for chronological sorting
- Composite index on `(Page, ElementKey, Status)` for efficient dashboard queries

**Lifecycle**:
- Created when editor submits change
- Status = Pending until reviewed
- On approval: Content copied to SiteContent, Status = Approved
- On rejection: Status = Rejected, ReviewNotes populated
- Retention: Approved/Rejected records kept for 30 days, then archived to SiteContentLog

---

### 3. SiteContentLog (Historical Archive)

**Purpose**: Immutable audit trail of all content changes for compliance and rollback capability.

```csharp
public class SiteContentLog
{
    public int Id { get; set; }                      // Primary key
    
    [Required, MaxLength(100)]
    public string Page { get; set; }
    
    [Required, MaxLength(100)]
    public string ElementKey { get; set; }
    
    [Required]
    public string Action { get; set; }               // "Created", "Updated", "Approved", "Rejected"
    
    public string? OldContent { get; set; }          // Previous content (null on create)
    
    public string? NewContent { get; set; }          // New content (null on delete)
    
    [MaxLength(450)]
    public string? ActorUserId { get; set; }         // Who made the change
    
    [MaxLength(256)]
    public string? ActorUserName { get; set; }
    
    public DateTime Timestamp { get; set; }          // UTC timestamp
    
    public int? ProposalId { get; set; }             // FK to ProposedSiteEdit (if applicable)
    
    public int Version { get; set; }                 // Version number at time of change
}
```

**Constraints**:
- Index on `(Page, ElementKey)` for element history queries
- Index on `Timestamp` for chronological queries
- Index on `ActorUserId` for user activity reports
- No foreign keys (archive persists even if source records deleted)

**Population**:
- Automatically created on SiteContent approval via DbContext.SaveChangesAsync override
- Manually created on proposal rejection (for audit trail)
- Retention: 90 days (matches existing AuditLog retention policy)

---

## Data Rules & Validation

### Uniqueness Constraints

| Table | Constraint | Enforcement |
|-------|-----------|-------------|
| SiteContent | `(Page, ElementKey)` unique | Database unique index + EF validation |
| ProposedSiteEdit | Multiple pending proposals allowed per element | No constraint (last submitted wins on approval) |
| SiteContentLog | No uniqueness required | Append-only log |

### Content Length Limits

**Enforcement Strategy**: Three-layer validation
1. **Client-side**: JavaScript character counter prevents submission
2. **Server-side**: Model validation attribute checks length
3. **Database**: `MaxLength` column stores limit, `Content` column has no DB limit

**Length Calculation**:
- Plain Text: Character count excludes HTML tags (none allowed)
- Rich Text: Character count includes HTML tags
- List: Character count includes HTML tags
- Image URL: Character count of full URL

**Example Validation**:
```csharp
// In ProposedSiteEdit validation
var siteContent = await _context.SiteContent
    .FirstOrDefaultAsync(sc => sc.Page == proposal.Page && sc.ElementKey == proposal.ElementKey);

if (proposal.ProposedContent.Length > siteContent.MaxLength)
{
    ModelState.AddModelError(nameof(proposal.ProposedContent), 
        $"Content exceeds maximum length of {siteContent.MaxLength} characters.");
}
```

### Content Type Validation

**Plain Text** (`ContentType.PlainText`):
- No HTML tags allowed
- Line breaks preserved as `\n`
- Sanitization: Strip all HTML tags
- Example: `"Stories that Inspire Courage and Truth"`

**Rich Text** (`ContentType.RichText`):
- Allowed tags: `<p>`, `<strong>`, `<em>`, `<br>`
- Sanitization: HtmlSanitizer with whitelist
- Example: `"<p>We research, write, and present <strong>creative stories</strong>...</p>"`

**List** (`ContentType.List`):
- Allowed tags: `<ul>`, `<ol>`, `<li>`
- Nested lists supported (max 2 levels)
- Sanitization: HtmlSanitizer with whitelist
- Example: `"<ul><li>Expand radio partnerships</li><li>Put on programs</li></ul>"`

**Image URL** (`ContentType.ImageUrl`):
- Must match URL pattern: `^(https?://|/).*\.(jpg|jpeg|png|gif|webp)$`
- Relative paths allowed: `/uploads/images/photo.jpg`
- Absolute URLs allowed: `https://example.com/photo.jpg`
- No HTML sanitization (URL validation only)

**Sanitization Service**:
```csharp
public interface IContentSanitizer
{
    string Sanitize(string content, ContentType contentType);
    bool Validate(string content, ContentType contentType, int maxLength, out string error);
}
```

---

## Caching Strategy

### Cache Architecture

```
┌──────────────┐
│   Request    │
└──────┬───────┘
       │
       ▼
┌──────────────────┐     Cache Miss     ┌──────────────┐
│  Memory Cache    │ ─────────────────► │   Database   │
│  (IMemoryCache)  │ ◄───────────────── │  SiteContent │
└──────────────────┘     Load & Cache   └──────────────┘
       │
       │ Cache Hit
       ▼
┌──────────────┐
│   Response   │
└──────────────┘
```

### Cache Configuration

**Development Environment**:
- **Provider**: `IMemoryCache` (in-process)
- **TTL**: 60 minutes (sliding expiration)
- **Size Limit**: 100 MB
- **Eviction**: LRU (Least Recently Used)

**Production Environment**:
- **Provider**: Redis distributed cache (future enhancement)
- **TTL**: 60 minutes (sliding expiration)
- **Invalidation**: On approval/rejection
- **Fallback**: IMemoryCache if Redis unavailable

### Cache Keys

**Pattern**: `sitecontent:{page}:{elementKey}`

Examples:
- `sitecontent:Home:hero_title`
- `sitecontent:AboutUs:mission_text`
- `sitecontent:Donate:faq_tax_answer`

**Wildcard Invalidation**: `sitecontent:{page}:*` clears all elements on a page

### Cache Operations

**Read Operation**:
```csharp
public async Task<string> GetContentAsync(string page, string elementKey)
{
    var cacheKey = $"sitecontent:{page}:{elementKey}";
    
    if (_cache.TryGetValue(cacheKey, out string cachedContent))
        return cachedContent;
    
    var content = await _context.SiteContent
        .Where(sc => sc.Page == page && sc.ElementKey == elementKey)
        .Select(sc => sc.Content)
        .FirstOrDefaultAsync();
    
    if (content != null)
    {
        _cache.Set(cacheKey, content, TimeSpan.FromMinutes(60));
    }
    
    return content ?? string.Empty;
}
```

**Invalidation on Approval**:
```csharp
public async Task ApproveProposalAsync(int proposalId)
{
    var proposal = await _context.ProposedSiteEdits
        .Include(p => p.SiteContent)
        .FirstOrDefaultAsync(p => p.Id == proposalId);
    
    // Update published content
    proposal.SiteContent.Content = proposal.ProposedContent;
    proposal.SiteContent.LastModified = DateTime.UtcNow;
    proposal.SiteContent.ModifiedBy = currentUserId;
    proposal.SiteContent.Version++;
    
    // Mark proposal as approved
    proposal.Status = ProposalStatus.Approved;
    proposal.ReviewedBy = currentUserId;
    proposal.ReviewedAt = DateTime.UtcNow;
    
    await _context.SaveChangesAsync();
    
    // Invalidate cache
    var cacheKey = $"sitecontent:{proposal.Page}:{proposal.ElementKey}";
    _cache.Remove(cacheKey);
}
```

### Cache Warming

**Strategy**: Lazy loading (cache on first request)
- No pre-warming on application startup
- Cache naturally populates as pages are visited
- Admin dashboard does not cache (always fresh data)

**Rationale**: 78 elements × ~500 bytes average = ~39 KB total, minimal memory footprint

---

## Database Migration Strategy

### Initial Migration: `AddSiteContentTables`

**Creates**:
1. `SiteContent` table with unique index on `(Page, ElementKey)`
2. `ProposedSiteEdit` table with foreign key to `SiteContent`
3. `SiteContentLog` table (no foreign keys)

**Seeds**:
- All 78 elements from Phase 0 inventory
- `Content` values from current views (extracted via script)
- `ContentType` and `MaxLength` from Phase 0 specifications
- `ModifiedBy` = "system", `Version` = 1

### Seed Data Format

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Create tables...
    
    // Seed data
    migrationBuilder.InsertData(
        table: "SiteContent",
        columns: new[] { "Page", "ElementKey", "ContentType", "Content", "MaxLength", "LastModified", "ModifiedBy", "Version" },
        values: new object[,]
        {
            { "Home", "hero_title", 0, "Stories that Inspire Courage and Truth", 100, DateTime.UtcNow, "system", 1 },
            { "Home", "hero_subtitle", 0, "Stories from our past, for our present, guiding our future", 150, DateTime.UtcNow, "system", 1 },
            // ... 76 more rows
        });
}
```

### Rollback Strategy

**Scenario**: Need to revert to previous content version

**Approach**:
1. Query `SiteContentLog` for previous version
2. Create new `ProposedSiteEdit` with old content
3. Auto-approve to restore (or manual review)

**Implementation**:
```csharp
public async Task<int> ProposeRollbackAsync(string page, string elementKey, int targetVersion)
{
    var logEntry = await _context.SiteContentLog
        .Where(l => l.Page == page && l.ElementKey == elementKey && l.Version == targetVersion)
        .FirstOrDefaultAsync();
    
    if (logEntry?.NewContent == null)
        throw new InvalidOperationException("Target version not found");
    
    var proposal = new ProposedSiteEdit
    {
        Page = page,
        ElementKey = elementKey,
        ProposedContent = logEntry.NewContent,
        SubmittedBy = currentUserId,
        SubmittedByName = currentUserName,
        SubmittedAt = DateTime.UtcNow,
        Status = ProposalStatus.Pending,
        ReviewNotes = $"Rollback to version {targetVersion}"
    };
    
    _context.ProposedSiteEdits.Add(proposal);
    await _context.SaveChangesAsync();
    
    return proposal.Id;
}
```

---

## Data Access Patterns

### Read Pattern (View Rendering)

**Frequency**: Every page load
**Performance Target**: < 5ms (cached), < 50ms (uncached)

```csharp
// In view or helper
@await ContentService.GetAsync("Home", "hero_title")
```

### Write Pattern (Proposal Submission)

**Frequency**: Occasional (editor actions)
**Performance Target**: < 500ms

```csharp
// In controller
var proposal = new ProposedSiteEdit { /* ... */ };
await _context.ProposedSiteEdits.AddAsync(proposal);
await _context.SaveChangesAsync();
```

### Approval Pattern (Admin Action)

**Frequency**: Occasional (admin reviews)
**Performance Target**: < 1s (includes cache invalidation)

```csharp
// In service
await ApproveProposalAsync(proposalId);
// Triggers: SiteContent update, cache invalidation, log entry creation
```

### History Query Pattern (Audit/Rollback)

**Frequency**: Rare (admin investigations)
**Performance Target**: < 2s

```csharp
// In controller
var history = await _context.SiteContentLog
    .Where(l => l.Page == page && l.ElementKey == elementKey)
    .OrderByDescending(l => l.Timestamp)
    .Take(20)
    .ToListAsync();
```

---

## Performance Considerations

### Database Indexes

**Critical Indexes** (created in migration):
- `SiteContent`: `(Page, ElementKey)` unique, `Page`, `LastModified`
- `ProposedSiteEdit`: `Status`, `SubmittedBy`, `(Page, ElementKey, Status)`, `SubmittedAt`
- `SiteContentLog`: `(Page, ElementKey)`, `Timestamp`, `ActorUserId`

**Query Optimization**:
- Use `.AsNoTracking()` for read-only queries
- Project only needed columns with `.Select()`
- Batch approval operations to reduce round-trips

### Cache Performance

**Hit Rate Target**: > 95% for published content
**Memory Usage**: ~100 KB for all 78 elements (negligible)
**Invalidation Latency**: < 100ms (in-memory cache)

### Scalability

**Current Scale**: 78 elements, ~10 proposals/day, ~100 page views/day
**Growth Projection**: 200 elements, ~50 proposals/day, ~10,000 page views/day
**Bottlenecks**: None anticipated at projected scale
**Future Optimization**: Redis cache for multi-server deployments

---

## Success Criteria Checklist

- [x] **Clear storage model**: Three tables with distinct purposes documented
- [x] **Uniqueness constraints**: `(Page, ElementKey)` unique in SiteContent
- [x] **Content length limits**: MaxLength column + validation logic defined
- [x] **Content type rules**: Four types with sanitization rules specified
- [x] **Caching strategy**: IMemoryCache for dev, Redis for production (future)
- [x] **Migration plan**: Seed data strategy with 78 initial elements
- [x] **Rollback capability**: SiteContentLog enables version restoration
- [x] **Performance targets**: < 5ms cached reads, < 1s approvals
- [x] **No ambiguity**: All fields, constraints, and operations explicitly defined

---

## Implementation Checklist for Dev Team

### Models (TWS.Web/Models/)
- [ ] Create `SiteContent.cs` entity
- [ ] Create `ProposedSiteEdit.cs` entity
- [ ] Create `SiteContentLog.cs` entity
- [ ] Create `ContentType` enum
- [ ] Create `ProposalStatus` enum

### DbContext (TWS.Web/Data/ApplicationDbContext.cs)
- [ ] Add `DbSet<SiteContent>` property
- [ ] Add `DbSet<ProposedSiteEdit>` property
- [ ] Add `DbSet<SiteContentLog>` property
- [ ] Configure unique index on `(Page, ElementKey)` in OnModelCreating
- [ ] Configure foreign key relationships
- [ ] Configure additional indexes

### Migration
- [ ] Create migration: `dotnet ef migrations add AddSiteContentTables`
- [ ] Add seed data for 78 elements in migration Up method
- [ ] Test migration: `dotnet ef database update`
- [ ] Verify seed data in database

### Services (TWS.Web/Services/)
- [ ] Create `IContentSanitizer` interface
- [ ] Implement `ContentSanitizer` service with HtmlSanitizer
- [ ] Create `ISiteContentService` interface
- [ ] Implement `SiteContentService` with caching logic
- [ ] Register services in Program.cs

### Validation
- [ ] Add validation attributes to models
- [ ] Implement content length validation
- [ ] Implement content type validation
- [ ] Add unit tests for validation logic

This completes Phase 1 with a fully specified, implementation-ready data model.

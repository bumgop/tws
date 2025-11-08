# Editor Mode - Phase 2: Services & Business Logic

## Service Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                     Presentation Layer                       │
│              (Controllers, Views, Tag Helpers)               │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                      Service Layer                           │
│  ┌──────────────────┐  ┌──────────────────┐  ┌───────────┐ │
│  │ ISiteContentSvc  │  │ IContentSanitizer│  │ IAuditLog │ │
│  └──────────────────┘  └──────────────────┘  └───────────┘ │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                       Data Layer                             │
│              (ApplicationDbContext, Cache)                   │
└─────────────────────────────────────────────────────────────┘
```

---

## Core Services

### 1. ISiteContentService

**Purpose**: Primary service for reading published content and managing the content lifecycle.

**Interface**:
```csharp
public interface ISiteContentService
{
    // Read Operations
    Task<string> GetContentAsync(string page, string elementKey);
    Task<SiteContent?> GetSiteContentAsync(string page, string elementKey);
    Task<Dictionary<string, string>> GetPageContentAsync(string page);
    Task<List<SiteContent>> GetAllContentAsync();
    
    // Metadata Operations
    Task<ContentType> GetContentTypeAsync(string page, string elementKey);
    Task<int> GetMaxLengthAsync(string page, string elementKey);
    
    // Cache Operations
    void InvalidateCache(string page, string elementKey);
    void InvalidatePageCache(string page);
    void InvalidateAllCache();
}
```

**Behavior Specifications**:

#### GetContentAsync(page, elementKey)
- **Returns**: Content string or empty string if not found
- **Caching**: Checks cache first, loads from DB on miss
- **Performance**: < 5ms (cached), < 50ms (uncached)
- **Authorization**: Public (no auth required)
- **Example**:
  ```csharp
  var title = await _contentService.GetContentAsync("Home", "hero_title");
  // Returns: "Stories that Inspire Courage and Truth"
  ```

#### GetSiteContentAsync(page, elementKey)
- **Returns**: Full SiteContent entity or null
- **Caching**: No caching (used for admin operations)
- **Performance**: < 50ms
- **Authorization**: Admin only
- **Use Case**: Admin dashboard, proposal comparison

#### GetPageContentAsync(page)
- **Returns**: Dictionary<elementKey, content> for entire page
- **Caching**: Batch cache lookup, single DB query on miss
- **Performance**: < 100ms
- **Authorization**: Public
- **Use Case**: Page rendering optimization

#### InvalidateCache(page, elementKey)
- **Action**: Removes specific cache entry
- **Trigger**: On proposal approval
- **Performance**: < 10ms
- **Authorization**: Internal (called by approval service)

---

### 2. IProposalService

**Purpose**: Manages the proposal lifecycle from submission to approval/rejection.

**Interface**:
```csharp
public interface IProposalService
{
    // Proposal Submission
    Task<int> ProposeEditAsync(string page, string elementKey, string proposedContent);
    Task<bool> CanProposeEditAsync(string page, string elementKey);
    
    // Proposal Retrieval
    Task<List<ProposedSiteEdit>> GetPendingProposalsAsync();
    Task<List<ProposedSiteEdit>> GetProposalsByUserAsync(string userId);
    Task<ProposedSiteEdit?> GetProposalAsync(int proposalId);
    Task<ProposalComparisonDto> GetProposalComparisonAsync(int proposalId);
    
    // Proposal Actions
    Task ApproveProposalAsync(int proposalId, string? reviewNotes = null);
    Task RejectProposalAsync(int proposalId, string reviewNotes);
    Task<int> GetPendingCountAsync();
    
    // Bulk Operations
    Task ApproveMultipleAsync(int[] proposalIds);
    Task RejectMultipleAsync(int[] proposalIds, string reviewNotes);
}
```

**Behavior Specifications**:

#### ProposeEditAsync(page, elementKey, proposedContent)
- **Validates**: Content length, content type, sanitization
- **Creates**: ProposedSiteEdit record with Status = Pending
- **Audits**: Logs proposal submission
- **Returns**: Proposal ID
- **Authorization**: Editor or Admin role required
- **Throws**: ValidationException if content invalid
- **Example**:
  ```csharp
  var proposalId = await _proposalService.ProposeEditAsync(
      "Home", 
      "hero_title", 
      "New Title That Inspires"
  );
  ```

#### ApproveProposalAsync(proposalId, reviewNotes)
- **Updates**: SiteContent with proposed content
- **Increments**: Version number
- **Marks**: Proposal as Approved
- **Invalidates**: Cache for affected element
- **Logs**: Approval action to SiteContentLog
- **Authorization**: Admin role required
- **Throws**: UnauthorizedAccessException if not admin
- **Performance**: < 1s (includes cache invalidation)

#### RejectProposalAsync(proposalId, reviewNotes)
- **Marks**: Proposal as Rejected
- **Stores**: Review notes
- **Logs**: Rejection action to SiteContentLog
- **Authorization**: Admin role required
- **No Cache Impact**: Published content unchanged

#### GetProposalComparisonAsync(proposalId)
- **Returns**: DTO with original and proposed content side-by-side
- **Includes**: Metadata (submitter, date, content type)
- **Authorization**: Admin role required
- **Use Case**: Admin review interface

---

### 3. IContentSanitizer

**Purpose**: Sanitizes and validates content based on content type.

**Interface**:
```csharp
public interface IContentSanitizer
{
    string Sanitize(string content, ContentType contentType);
    bool Validate(string content, ContentType contentType, int maxLength, out List<string> errors);
    string StripHtml(string content);
}
```

**Behavior Specifications**:

#### Sanitize(content, contentType)
- **PlainText**: Strips all HTML tags, preserves line breaks
- **RichText**: Allows `<p>`, `<strong>`, `<em>`, `<br>`, strips all else
- **List**: Allows `<ul>`, `<ol>`, `<li>`, strips all else
- **ImageUrl**: No sanitization, URL validation only
- **Returns**: Sanitized content string
- **Performance**: < 10ms
- **Example**:
  ```csharp
  var sanitized = _sanitizer.Sanitize(
      "<script>alert('xss')</script><p>Safe text</p>", 
      ContentType.RichText
  );
  // Returns: "<p>Safe text</p>"
  ```

#### Validate(content, contentType, maxLength, out errors)
- **Checks**: Length limit, allowed HTML tags, URL format
- **Returns**: true if valid, false otherwise
- **Outputs**: List of validation error messages
- **Example**:
  ```csharp
  if (!_sanitizer.Validate(content, ContentType.RichText, 500, out var errors))
  {
      foreach (var error in errors)
          ModelState.AddModelError("Content", error);
  }
  ```

**Sanitization Rules**:

| Content Type | Allowed Tags | Additional Rules |
|--------------|--------------|------------------|
| PlainText | None | Strip all HTML, preserve `\n` |
| RichText | `<p>`, `<strong>`, `<em>`, `<br>` | Remove attributes, nested tags OK |
| List | `<ul>`, `<ol>`, `<li>` | Max 2 levels nesting |
| ImageUrl | N/A | Regex: `^(https?://\|/).*\.(jpg\|jpeg\|png\|gif\|webp)$` |

---

### 4. IContentHistoryService

**Purpose**: Manages content version history and rollback operations.

**Interface**:
```csharp
public interface IContentHistoryService
{
    Task<List<SiteContentLog>> GetHistoryAsync(string page, string elementKey, int take = 20);
    Task<SiteContentLog?> GetVersionAsync(string page, string elementKey, int version);
    Task<int> ProposeRollbackAsync(string page, string elementKey, int targetVersion);
    Task<Dictionary<string, int>> GetRecentActivityAsync(int days = 7);
}
```

**Behavior Specifications**:

#### GetHistoryAsync(page, elementKey, take)
- **Returns**: Chronological list of changes (newest first)
- **Includes**: Old/new content, actor, timestamp, action
- **Authorization**: Admin role required
- **Performance**: < 100ms
- **Use Case**: Audit trail, rollback selection

#### ProposeRollbackAsync(page, elementKey, targetVersion)
- **Finds**: Content from SiteContentLog at target version
- **Creates**: New ProposedSiteEdit with historical content
- **Returns**: Proposal ID for admin review
- **Authorization**: Admin role required
- **Use Case**: Undo unwanted changes

---

## Authorization Rules

### Role Definitions

| Role | Permissions |
|------|-------------|
| **Public** | Read published content only |
| **Editor** | Read + Propose edits |
| **Admin** | Read + Propose + Approve/Reject + View history |

### Permission Matrix

| Operation | Public | Editor | Admin |
|-----------|--------|--------|-------|
| GetContentAsync | ✓ | ✓ | ✓ |
| GetPageContentAsync | ✓ | ✓ | ✓ |
| ProposeEditAsync | ✗ | ✓ | ✓ |
| GetPendingProposalsAsync | ✗ | ✗ | ✓ |
| ApproveProposalAsync | ✗ | ✗ | ✓ |
| RejectProposalAsync | ✗ | ✗ | ✓ |
| GetHistoryAsync | ✗ | ✗ | ✓ |
| ProposeRollbackAsync | ✗ | ✗ | ✓ |

### Authorization Implementation

**Service-Level Checks**:
```csharp
public async Task ApproveProposalAsync(int proposalId, string? reviewNotes = null)
{
    // Check authorization
    if (!_httpContextAccessor.HttpContext.User.IsInRole("Admin"))
        throw new UnauthorizedAccessException("Only admins can approve proposals.");
    
    // Business logic...
}
```

**Controller-Level Attributes**:
```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SiteEditsController : Controller
{
    // All actions require Admin role
}

[Authorize(Roles = "Editor,Admin")]
public async Task<IActionResult> ProposeEdit(ProposalViewModel model)
{
    // Editors and Admins can propose
}
```

---

## Validation Rules

### Content Validation Pipeline

```
User Input
    │
    ▼
┌─────────────────────┐
│ Client Validation   │  Character counter, basic format
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Model Validation    │  [Required], [MaxLength] attributes
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Service Validation  │  Content type rules, sanitization
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Database Constraint │  Unique index, FK constraints
└─────────────────────┘
```

### Validation Rules by Content Type

**PlainText**:
```csharp
public bool ValidatePlainText(string content, int maxLength, out List<string> errors)
{
    errors = new List<string>();
    
    if (content.Length > maxLength)
        errors.Add($"Content exceeds {maxLength} characters.");
    
    if (content.Contains("<") || content.Contains(">"))
        errors.Add("HTML tags not allowed in plain text.");
    
    return errors.Count == 0;
}
```

**RichText**:
```csharp
public bool ValidateRichText(string content, int maxLength, out List<string> errors)
{
    errors = new List<string>();
    
    var sanitized = _htmlSanitizer.Sanitize(content);
    
    if (sanitized.Length > maxLength)
        errors.Add($"Content exceeds {maxLength} characters (including HTML).");
    
    if (sanitized != content)
        errors.Add("Content contains disallowed HTML tags.");
    
    return errors.Count == 0;
}
```

**ImageUrl**:
```csharp
public bool ValidateImageUrl(string url, int maxLength, out List<string> errors)
{
    errors = new List<string>();
    
    if (url.Length > maxLength)
        errors.Add($"URL exceeds {maxLength} characters.");
    
    var pattern = @"^(https?://|/).*\.(jpg|jpeg|png|gif|webp)$";
    if (!Regex.IsMatch(url, pattern, RegexOptions.IgnoreCase))
        errors.Add("Invalid image URL format.");
    
    return errors.Count == 0;
}
```

---

## Caching & Invalidation Design

### Cache Invalidation Triggers

| Event | Invalidation Action | Scope |
|-------|---------------------|-------|
| Proposal Approved | Invalidate single element | `sitecontent:{page}:{elementKey}` |
| Bulk Approval | Invalidate multiple elements | Multiple keys |
| Manual Refresh | Invalidate page or all | `sitecontent:{page}:*` or all |

### Invalidation Flow

```
Admin Approves Proposal
    │
    ▼
┌─────────────────────────┐
│ Update SiteContent      │
│ (Version++, Content)    │
└──────────┬──────────────┘
           │
           ▼
┌─────────────────────────┐
│ Mark Proposal Approved  │
└──────────┬──────────────┘
           │
           ▼
┌─────────────────────────┐
│ Create SiteContentLog   │
└──────────┬──────────────┘
           │
           ▼
┌─────────────────────────┐
│ Invalidate Cache        │  _cache.Remove(cacheKey)
└──────────┬──────────────┘
           │
           ▼
┌─────────────────────────┐
│ Audit Log Entry         │
└─────────────────────────┘
```

### Cache Invalidation Implementation

```csharp
public void InvalidateCache(string page, string elementKey)
{
    var cacheKey = $"sitecontent:{page}:{elementKey}";
    _cache.Remove(cacheKey);
    
    _logger.LogInformation(
        "Cache invalidated for {Page}:{ElementKey}", 
        page, 
        elementKey
    );
}

public void InvalidatePageCache(string page)
{
    // Get all element keys for page
    var elementKeys = _context.SiteContent
        .Where(sc => sc.Page == page)
        .Select(sc => sc.ElementKey)
        .ToList();
    
    foreach (var key in elementKeys)
    {
        InvalidateCache(page, key);
    }
}
```

### Cache Warming Strategy

**No Pre-Warming**: Cache populates lazily on first request
- Rationale: 78 elements × 500 bytes = ~39 KB, negligible memory
- First request after invalidation: ~50ms (DB query)
- Subsequent requests: ~5ms (cache hit)

---

## Service Registration

**Program.cs Configuration**:
```csharp
// Content services
builder.Services.AddScoped<ISiteContentService, SiteContentService>();
builder.Services.AddScoped<IProposalService, ProposalService>();
builder.Services.AddScoped<IContentSanitizer, ContentSanitizer>();
builder.Services.AddScoped<IContentHistoryService, ContentHistoryService>();

// Memory cache (already registered)
builder.Services.AddMemoryCache();

// HTTP context for user info
builder.Services.AddHttpContextAccessor();
```

---

## API Behavior Examples

### Example 1: Editor Proposes Change

```csharp
// Controller action
[Authorize(Roles = "Editor,Admin")]
[HttpPost]
public async Task<IActionResult> ProposeEdit(string page, string elementKey, string content)
{
    try
    {
        var proposalId = await _proposalService.ProposeEditAsync(page, elementKey, content);
        return Json(new { success = true, proposalId });
    }
    catch (ValidationException ex)
    {
        return Json(new { success = false, errors = ex.Errors });
    }
}
```

**Service Logic**:
1. Get SiteContent for validation metadata
2. Sanitize content based on ContentType
3. Validate length and format
4. Create ProposedSiteEdit record
5. Log audit entry
6. Return proposal ID

### Example 2: Admin Approves Proposal

```csharp
// Controller action
[Authorize(Roles = "Admin")]
[HttpPost]
public async Task<IActionResult> ApproveProposal(int proposalId)
{
    await _proposalService.ApproveProposalAsync(proposalId);
    return RedirectToAction("PendingProposals");
}
```

**Service Logic**:
1. Load ProposedSiteEdit with SiteContent
2. Update SiteContent.Content
3. Increment SiteContent.Version
4. Mark proposal as Approved
5. Create SiteContentLog entry
6. Invalidate cache
7. Log audit entry

### Example 3: View Renders Content

```csharp
// In Razor view or Tag Helper
@inject ISiteContentService ContentService

<h1>@await ContentService.GetContentAsync("Home", "hero_title")</h1>
```

**Service Logic**:
1. Check cache for key `sitecontent:Home:hero_title`
2. If hit: return cached value (< 5ms)
3. If miss: query database, cache result, return (< 50ms)

---

## Error Handling

### Exception Types

```csharp
public class ContentValidationException : Exception
{
    public List<string> Errors { get; set; }
    public ContentValidationException(List<string> errors) 
        : base("Content validation failed")
    {
        Errors = errors;
    }
}

public class ProposalNotFoundException : Exception
{
    public int ProposalId { get; set; }
    public ProposalNotFoundException(int proposalId) 
        : base($"Proposal {proposalId} not found")
    {
        ProposalId = proposalId;
    }
}
```

### Error Handling Strategy

**Service Layer**: Throw specific exceptions
**Controller Layer**: Catch and convert to user-friendly responses
**Client Layer**: Display validation errors inline

---

## Success Criteria Checklist

- [x] **Service contracts defined**: 4 interfaces with clear method signatures
- [x] **Authorization rules**: Role-based matrix (Public/Editor/Admin)
- [x] **Validation rules**: Content type-specific validation logic
- [x] **Sanitization design**: HtmlSanitizer with whitelists per type
- [x] **Caching strategy**: Invalidation on approval, lazy loading
- [x] **API behavior examples**: Propose, approve, render workflows
- [x] **Error handling**: Custom exceptions with meaningful messages
- [x] **Performance targets**: < 5ms cached, < 1s approval
- [x] **Team agreement**: Clear specs for implementation

This completes Phase 2 with implementation-ready service specifications.

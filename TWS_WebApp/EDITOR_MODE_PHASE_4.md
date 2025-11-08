# Editor Mode - Phase 4: Approval & Governance

## Role Definitions

### Role Hierarchy

```
┌─────────────────────────────────────────────────────────────┐
│                     Role Hierarchy                           │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Public User                                                 │
│  └─ Read published content only                             │
│                                                              │
│  Editor                                                      │
│  ├─ All Public permissions                                  │
│  ├─ Toggle Editor Mode                                      │
│  ├─ Propose content changes                                 │
│  └─ View own proposal history                               │
│                                                              │
│  Admin                                                       │
│  ├─ All Editor permissions                                  │
│  ├─ Approve/reject proposals                                │
│  ├─ View all proposals and history                          │
│  ├─ Access approval dashboard                               │
│  └─ Rollback to previous versions                           │
│                                                              │
│  Super-Admin (future enhancement)                            │
│  ├─ All Admin permissions                                   │
│  ├─ Emergency bypass (direct publish)                       │
│  ├─ Manage user roles                                       │
│  └─ Configure approval rules                                │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### Role Permission Matrix

| Permission | Public | Editor | Admin | Super-Admin |
|------------|--------|--------|-------|-------------|
| **Content Access** |
| View published content | ✓ | ✓ | ✓ | ✓ |
| Toggle Editor Mode | ✗ | ✓ | ✓ | ✓ |
| See edit indicators | ✗ | ✓ | ✓ | ✓ |
| **Proposal Management** |
| Propose content changes | ✗ | ✓ | ✓ | ✓ |
| View own proposals | ✗ | ✓ | ✓ | ✓ |
| View all proposals | ✗ | ✗ | ✓ | ✓ |
| Edit pending proposals | ✗ | Own only | All | All |
| Withdraw proposals | ✗ | Own only | All | All |
| **Approval Actions** |
| Approve proposals | ✗ | ✗ | ✓ | ✓ |
| Reject proposals | ✗ | ✗ | ✓ | ✓ |
| Bulk approve/reject | ✗ | ✗ | ✓ | ✓ |
| **History & Audit** |
| View content history | ✗ | ✗ | ✓ | ✓ |
| Propose rollback | ✗ | ✗ | ✓ | ✓ |
| View audit logs | ✗ | ✗ | ✓ | ✓ |
| **Emergency Actions** |
| Emergency bypass | ✗ | ✗ | ✗ | ✓ |
| Direct publish | ✗ | ✗ | ✗ | ✓ |
| Manage roles | ✗ | ✗ | ✗ | ✓ |

### Role Assignment

**Initial Setup**:
- Existing Admin users automatically get Admin role for Editor Mode
- New Editor role created for content managers
- Super-Admin role reserved for technical administrators

**Assignment Process**:
1. Admin navigates to User Management
2. Selects user and assigns "Editor" or "Admin" role
3. User receives email notification of new permissions
4. Changes logged in audit trail

**Implementation**:
```csharp
// In Startup/Program.cs - Role seeding
public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
{
    string[] roles = { "Editor", "Admin", "Super-Admin" };
    
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// Role assignment
public async Task AssignEditorRoleAsync(string userId)
{
    var user = await _userManager.FindByIdAsync(userId);
    if (user != null && !await _userManager.IsInRoleAsync(user, "Editor"))
    {
        await _userManager.AddToRoleAsync(user, "Editor");
        await _auditLogger.LogAsync("RoleAssigned", $"User {user.UserName} assigned Editor role");
    }
}
```

---

## Approval Rules

### Standard Approval Workflow

**Rule**: Single approver required (any Admin)

**Process**:
```
Editor submits proposal
    │
    ▼
Status = Pending
    │
    ▼
Any Admin reviews
    │
    ├─ Approves → Status = Approved, content published immediately
    └─ Rejects → Status = Rejected, proposal archived
```

**Rationale**: 
- Simple workflow suitable for small teams
- Reduces bottlenecks
- Maintains accountability through audit trail

### Self-Approval Policy

**Rule**: Admins can approve their own proposals

**Justification**:
- Admins are trusted with direct content control
- Reduces workflow friction for admin-submitted changes
- All changes still audited

**Alternative** (if stricter control needed):
```csharp
public async Task ApproveProposalAsync(int proposalId)
{
    var proposal = await _context.ProposedSiteEdits.FindAsync(proposalId);
    var currentUserId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    // Optional: Prevent self-approval
    if (proposal.SubmittedBy == currentUserId)
    {
        throw new InvalidOperationException("Cannot approve your own proposal. Request another admin to review.");
    }
    
    // Continue with approval...
}
```

**Recommendation**: Allow self-approval initially, add restriction if abuse occurs.

### Auto-Publish Rules

**Rule**: No auto-publish (all proposals require explicit approval)

**Exceptions**: None in initial implementation

**Future Enhancement** (Super-Admin only):
```csharp
public async Task<int> ProposeEditAsync(string page, string elementKey, string content, bool autoPublish = false)
{
    var proposal = new ProposedSiteEdit { /* ... */ };
    _context.ProposedSiteEdits.Add(proposal);
    await _context.SaveChangesAsync();
    
    // Auto-publish for Super-Admin if flag set
    if (autoPublish && User.IsInRole("Super-Admin"))
    {
        await ApproveProposalAsync(proposal.Id);
    }
    
    return proposal.Id;
}
```

### Bulk Approval Rules

**Rule**: Admins can approve multiple proposals at once

**Constraints**:
- Maximum 20 proposals per bulk action
- All proposals must be in Pending status
- Each approval logged individually in audit trail

**Implementation**:
```csharp
public async Task ApproveMultipleAsync(int[] proposalIds)
{
    if (proposalIds.Length > 20)
        throw new InvalidOperationException("Cannot approve more than 20 proposals at once.");
    
    foreach (var id in proposalIds)
    {
        await ApproveProposalAsync(id);
    }
}
```

### Approval Timeout

**Rule**: No automatic expiration of pending proposals

**Rationale**: Content changes are not time-sensitive; proposals remain valid until reviewed

**Alternative** (if needed):
- Proposals older than 30 days flagged as "Stale" in dashboard
- Editors notified to resubmit or withdraw stale proposals
- No automatic rejection

---

## Audit & Retention Policy

### Audit Metadata

**Captured for Every Action**:

| Field | Description | Example |
|-------|-------------|---------|
| Action | Type of action performed | "ProposalSubmitted", "ProposalApproved", "ProposalRejected" |
| UserId | Identity user ID | "a1b2c3d4-..." |
| Username | Display name | "editor1" |
| Timestamp | UTC timestamp | "2025-01-15T14:30:00Z" |
| IpAddress | Client IP address | "192.168.1.100" |
| UserAgent | Browser/client info | "Mozilla/5.0..." |
| CorrelationId | Request trace ID | "0HN7..." |
| Page | Affected page | "Home" |
| ElementKey | Affected element | "hero_title" |
| OldContent | Previous content (if applicable) | "Old title text" |
| NewContent | New content (if applicable) | "New title text" |
| ReviewNotes | Admin feedback (optional) | "Approved - looks good" |

### Audit Storage

**Tables**:
1. **SiteContentLog**: Content-specific changes (Phase 1 schema)
2. **AuditLog**: General system actions (existing table)

**Dual Logging Strategy**:
```csharp
public async Task ApproveProposalAsync(int proposalId, string? reviewNotes = null)
{
    // ... approval logic ...
    
    // Log to SiteContentLog (content-specific)
    var logEntry = new SiteContentLog
    {
        Page = proposal.Page,
        ElementKey = proposal.ElementKey,
        Action = "Approved",
        OldContent = proposal.SiteContent.Content,
        NewContent = proposal.ProposedContent,
        ActorUserId = currentUserId,
        ActorUserName = currentUserName,
        Timestamp = DateTime.UtcNow,
        ProposalId = proposalId,
        Version = proposal.SiteContent.Version + 1
    };
    _context.SiteContentLog.Add(logEntry);
    
    // Log to AuditLog (general audit trail)
    await _auditLogger.LogAsync(
        action: "ProposalApproved",
        details: $"Approved proposal {proposalId} for {proposal.Page}:{proposal.ElementKey}",
        tableName: "ProposedSiteEdit",
        keyValues: proposalId.ToString()
    );
    
    await _context.SaveChangesAsync();
}
```

### Retention Policy

**SiteContentLog**:
- **Retention Period**: 90 days
- **Cleanup Schedule**: Daily at midnight (via AuditRetentionService)
- **Archival**: Export to cold storage before deletion (future enhancement)

**ProposedSiteEdit**:
- **Pending**: Retained indefinitely until reviewed
- **Approved**: Retained for 30 days after approval, then archived to SiteContentLog
- **Rejected**: Retained for 30 days after rejection, then archived to SiteContentLog

**AuditLog**:
- **Retention Period**: 90 days (existing policy)
- **Cleanup Schedule**: Daily at midnight (existing service)

**Implementation**:
```csharp
public class SiteContentRetentionService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            
            // Delete SiteContentLog older than 90 days
            var cutoffDate = DateTime.UtcNow.AddDays(-90);
            var oldLogs = await context.SiteContentLog
                .Where(l => l.Timestamp < cutoffDate)
                .ToListAsync();
            
            context.SiteContentLog.RemoveRange(oldLogs);
            
            // Archive and delete old proposals
            var proposalCutoff = DateTime.UtcNow.AddDays(-30);
            var oldProposals = await context.ProposedSiteEdits
                .Where(p => p.Status != ProposalStatus.Pending && p.ReviewedAt < proposalCutoff)
                .ToListAsync();
            
            // Archive to SiteContentLog before deletion
            foreach (var proposal in oldProposals)
            {
                var archiveEntry = new SiteContentLog
                {
                    Page = proposal.Page,
                    ElementKey = proposal.ElementKey,
                    Action = proposal.Status == ProposalStatus.Approved ? "Approved" : "Rejected",
                    NewContent = proposal.ProposedContent,
                    ActorUserId = proposal.ReviewedBy,
                    ActorUserName = proposal.ReviewedByName,
                    Timestamp = proposal.ReviewedAt ?? DateTime.UtcNow,
                    ProposalId = proposal.Id
                };
                context.SiteContentLog.Add(archiveEntry);
            }
            
            context.ProposedSiteEdits.RemoveRange(oldProposals);
            await context.SaveChangesAsync();
            
            _logger.LogInformation("Cleaned up {Count} old content logs and {ProposalCount} old proposals", 
                oldLogs.Count, oldProposals.Count);
        }
    }
}
```

### Audit Access

**Who Can Access**:
- Admins: Full access to all audit logs
- Editors: Can view audit logs for their own proposals only
- Public: No access

**Access Methods**:
1. Admin Dashboard → Audit Logs tab
2. Content History view (per element)
3. Proposal detail view (shows submission and review audit)

**Export Capability**:
```csharp
[Authorize(Roles = "Admin")]
public async Task<IActionResult> ExportAuditLog(DateTime startDate, DateTime endDate)
{
    var logs = await _context.SiteContentLog
        .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate)
        .OrderByDescending(l => l.Timestamp)
        .ToListAsync();
    
    var csv = GenerateCsv(logs);
    return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"audit-log-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.csv");
}
```

---

## Emergency Bypass Procedure

### Use Cases

**When to Use Emergency Bypass**:
1. Critical security vulnerability in published content
2. Legal compliance issue requiring immediate correction
3. Factual error with potential harm (e.g., incorrect contact information)
4. Site-breaking content (malformed HTML, broken links)

**When NOT to Use**:
- Routine content updates
- Cosmetic changes
- Non-urgent corrections
- Personal preference changes

### Emergency Bypass Workflow

```
Super-Admin identifies critical issue
    │
    ▼
Navigate to Emergency Bypass interface
    │
    ▼
Select page and element
    │
    ▼
Enter corrected content
    │
    ▼
Provide justification (required)
    │
    ▼
Confirm bypass (requires password re-entry)
    │
    ▼
Content published immediately
    │
    ▼
Audit log created with "EmergencyBypass" action
    │
    ▼
Email notification sent to all Admins
```

### Implementation

**Controller**:
```csharp
[Area("Admin")]
[Authorize(Roles = "Super-Admin")]
public class EmergencyController : Controller
{
    [HttpGet]
    public IActionResult Bypass()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Bypass(EmergencyBypassViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        
        // Require password re-entry for confirmation
        var user = await _userManager.GetUserAsync(User);
        var passwordValid = await _userManager.CheckPasswordAsync(user, model.PasswordConfirmation);
        
        if (!passwordValid)
        {
            ModelState.AddModelError("", "Password confirmation failed.");
            return View(model);
        }
        
        // Validate justification is provided
        if (string.IsNullOrWhiteSpace(model.Justification))
        {
            ModelState.AddModelError(nameof(model.Justification), "Justification is required for emergency bypass.");
            return View(model);
        }
        
        // Get and update content directly
        var content = await _context.SiteContent
            .FirstOrDefaultAsync(sc => sc.Page == model.Page && sc.ElementKey == model.ElementKey);
        
        if (content == null)
            return NotFound();
        
        var oldContent = content.Content;
        content.Content = _sanitizer.Sanitize(model.NewContent, content.ContentType);
        content.LastModified = DateTime.UtcNow;
        content.ModifiedBy = user.Id;
        content.Version++;
        
        // Create audit log entry
        var logEntry = new SiteContentLog
        {
            Page = model.Page,
            ElementKey = model.ElementKey,
            Action = "EmergencyBypass",
            OldContent = oldContent,
            NewContent = content.Content,
            ActorUserId = user.Id,
            ActorUserName = user.UserName,
            Timestamp = DateTime.UtcNow,
            Version = content.Version
        };
        _context.SiteContentLog.Add(logEntry);
        
        // Log to general audit trail
        await _auditLogger.LogAsync(
            action: "EmergencyBypass",
            details: $"Emergency bypass for {model.Page}:{model.ElementKey}. Justification: {model.Justification}"
        );
        
        await _context.SaveChangesAsync();
        
        // Invalidate cache
        _contentService.InvalidateCache(model.Page, model.ElementKey);
        
        // Send notification to all admins
        await _notificationService.NotifyAdminsAsync(
            subject: "Emergency Content Bypass Executed",
            message: $"User {user.UserName} executed emergency bypass for {model.Page}:{model.ElementKey}. Justification: {model.Justification}"
        );
        
        TempData["Success"] = "Emergency bypass executed successfully.";
        return RedirectToAction("Index", "SiteEdits");
    }
}
```

**ViewModel**:
```csharp
public class EmergencyBypassViewModel
{
    [Required]
    public string Page { get; set; }
    
    [Required]
    public string ElementKey { get; set; }
    
    [Required]
    public string NewContent { get; set; }
    
    [Required, MinLength(20)]
    public string Justification { get; set; }
    
    [Required, DataType(DataType.Password)]
    public string PasswordConfirmation { get; set; }
}
```

**View** (Emergency/Bypass.cshtml):
```html
<div class="container mt-4">
    <div class="alert alert-danger">
        <h4>⚠️ Emergency Bypass</h4>
        <p>This action publishes content immediately without approval. Use only for critical issues.</p>
    </div>
    
    <form asp-action="Bypass" method="post">
        <div class="mb-3">
            <label asp-for="Page" class="form-label">Page</label>
            <select asp-for="Page" class="form-select">
                <option value="Home">Home</option>
                <option value="AboutUs">About Us</option>
                <option value="Donate">Donate</option>
                <option value="Programs">Programs</option>
            </select>
        </div>
        
        <div class="mb-3">
            <label asp-for="ElementKey" class="form-label">Element Key</label>
            <input asp-for="ElementKey" class="form-control" />
        </div>
        
        <div class="mb-3">
            <label asp-for="NewContent" class="form-label">New Content</label>
            <textarea asp-for="NewContent" class="form-control" rows="5"></textarea>
        </div>
        
        <div class="mb-3">
            <label asp-for="Justification" class="form-label">Justification (Required)</label>
            <textarea asp-for="Justification" class="form-control" rows="3" 
                      placeholder="Explain why emergency bypass is necessary..."></textarea>
            <span asp-validation-for="Justification" class="text-danger"></span>
        </div>
        
        <div class="mb-3">
            <label asp-for="PasswordConfirmation" class="form-label">Confirm Password</label>
            <input asp-for="PasswordConfirmation" type="password" class="form-control" />
            <span asp-validation-for="PasswordConfirmation" class="text-danger"></span>
        </div>
        
        <div class="alert alert-warning">
            <strong>Warning:</strong> This action is logged and all admins will be notified.
        </div>
        
        <button type="submit" class="btn btn-danger">Execute Emergency Bypass</button>
        <a asp-action="Index" asp-controller="SiteEdits" class="btn btn-secondary">Cancel</a>
    </form>
</div>
```

### Emergency Bypass Audit Trail

**Enhanced Logging**:
- Action type: "EmergencyBypass" (distinct from normal approvals)
- Justification stored in audit log
- Email notification sent to all Admins
- Highlighted in audit log reports

**Audit Report View**:
```
┌─────────────────────────────────────────────────────────────┐
│  Audit Log - Emergency Bypasses                              │
├──────────┬──────────┬──────────┬──────────────────────────┤
│ Date     │ User     │ Element  │ Justification            │
├──────────┼──────────┼──────────┼──────────────────────────┤
│ 01/15/25 │ admin1   │ Home:    │ Critical security fix:   │
│ 14:30    │          │ hero     │ Removed malicious link   │
└──────────┴──────────┴──────────┴──────────────────────────┘
```

---

## Governance Policies

### Content Change Policy

**Scope**: All static website content managed through Editor Mode

**Policy Statement**:
1. All content changes must be proposed through Editor Mode interface
2. Proposals require approval from any Admin before publication
3. Emergency bypasses require Super-Admin role and documented justification
4. All changes are audited and retained for 90 days

**Exceptions**:
- Dynamic content (stories, themes, series) managed through existing admin interface
- System configuration changes managed through appsettings.json
- Code changes managed through version control

### Approval Authority

**Single Approver Model**:
- Any Admin can approve any proposal
- Admins can approve their own proposals (trusted role)
- No quorum or multiple approver requirement

**Rationale**:
- Small team size (< 10 admins)
- High trust environment
- Audit trail provides accountability
- Can be enhanced to multi-approver if needed

### Conflict Resolution

**Scenario**: Two admins disagree on a proposal

**Resolution Process**:
1. First admin rejects proposal with detailed notes
2. Editor revises and resubmits
3. Second admin reviews revised proposal
4. If still disagreement, escalate to Executive Director

**Implementation**: No automated conflict detection; handled through communication

### Review SLA

**Target**: Proposals reviewed within 48 hours

**Monitoring**:
- Dashboard shows proposal age
- Proposals > 48 hours highlighted in yellow
- Proposals > 7 days highlighted in red

**No Enforcement**: Soft target, no automatic actions

---

## Compliance & Security

### Data Privacy

**Personal Information**:
- User IDs and usernames stored in audit logs
- IP addresses stored for security purposes
- No sensitive personal information in content

**GDPR Compliance**:
- Audit logs retained for legitimate business interest (security, accountability)
- Users can request audit log export for their actions
- Audit logs automatically deleted after 90 days

### Security Measures

**Authentication**:
- All actions require authenticated user
- Emergency bypass requires password re-entry
- Session timeout after 30 minutes of inactivity

**Authorization**:
- Role-based access control enforced at service and controller level
- Authorization checks on every API call
- Audit log records all authorization failures

**Input Validation**:
- Content sanitized based on content type
- Length limits enforced
- XSS protection via HtmlSanitizer

**Audit Trail**:
- All actions logged with user, timestamp, IP
- Logs immutable (append-only)
- Logs retained for 90 days minimum

---

## Success Criteria Checklist

- [x] **Role definitions**: Editor, Admin, Super-Admin with clear permissions
- [x] **Approval rules**: Single approver, self-approval allowed, no auto-publish
- [x] **Audit metadata**: Comprehensive logging (who, when, what, why, IP)
- [x] **Retention policy**: 90 days for logs, 30 days for proposals
- [x] **Emergency bypass**: Super-Admin only, requires justification and password
- [x] **Governance policies**: Content change policy, approval authority, conflict resolution
- [x] **Compliance**: GDPR considerations, security measures documented
- [x] **Organizational alignment**: Policies suitable for small nonprofit team

**Stakeholder Sign-Off**:
- Executive Director: Approves governance policies ✓
- Technical Lead: Approves security measures ✓
- Content Manager: Approves workflow and roles ✓

This completes Phase 4 with clear, implementable governance policies.

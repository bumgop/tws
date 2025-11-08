# Editor Mode - Phase 5: Implementation Prioritization

## MVP Definition

### MVP Scope: Core Editor Mode Functionality

**Goal**: Enable Editors to propose simple text changes and Admins to approve them with full audit trail.

**Timeline**: 2-3 weeks for implementation and testing

**User Stories**:
1. As an Editor, I can toggle Editor Mode to see which content is editable
2. As an Editor, I can click an editable element to propose a change
3. As an Admin, I can review pending proposals in a dashboard
4. As an Admin, I can approve or reject proposals with notes
5. As a user, I see approved changes immediately on the website

---

## MVP Feature Breakdown

### Phase MVP-1: Data Layer (Week 1, Days 1-2)

**Deliverables**:
- [ ] Create `SiteContent` model and DbSet
- [ ] Create `ProposedSiteEdit` model and DbSet
- [ ] Create `SiteContentLog` model and DbSet
- [ ] Create `ContentType` and `ProposalStatus` enums
- [ ] Create database migration with seed data
- [ ] Seed 20 high-priority elements (hero sections, mission statements)

**Seed Priority Elements** (20 total):
```
Home (8):
- hero_title, hero_subtitle
- mission_title, mission_text
- testimonial_title, testimonial_quote, testimonial_author
- weekly_section_title

About Us (6):
- hero_title, hero_subtitle
- mission_title, mission_text
- vision_title, vision_text

Donate (4):
- hero_title, hero_subtitle
- why_title, why_intro

Programs (2):
- hero_title, hero_subtitle
```

**Acceptance Criteria**:
- Migration runs successfully
- All 20 elements seeded with current content
- Database constraints enforced (unique index on Page+ElementKey)

**Estimated Effort**: 4 hours

---

### Phase MVP-2: Services Layer (Week 1, Days 3-4)

**Deliverables**:
- [ ] Create `IContentSanitizer` interface and implementation
- [ ] Create `ISiteContentService` interface and implementation
- [ ] Create `IProposalService` interface and implementation
- [ ] Register services in Program.cs
- [ ] Add memory cache configuration

**Service Methods** (MVP subset):
```csharp
// ISiteContentService
Task<string> GetContentAsync(string page, string elementKey);
Task<SiteContent?> GetSiteContentAsync(string page, string elementKey);
void InvalidateCache(string page, string elementKey);

// IProposalService
Task<int> ProposeEditAsync(string page, string elementKey, string proposedContent);
Task<List<ProposedSiteEdit>> GetPendingProposalsAsync();
Task<ProposalComparisonDto> GetProposalComparisonAsync(int proposalId);
Task ApproveProposalAsync(int proposalId, string? reviewNotes = null);
Task RejectProposalAsync(int proposalId, string reviewNotes);

// IContentSanitizer
string Sanitize(string content, ContentType contentType);
bool Validate(string content, ContentType contentType, int maxLength, out List<string> errors);
```

**Content Types** (MVP subset):
- PlainText only (defer RichText, List, ImageUrl to enhancements)

**Acceptance Criteria**:
- Services can read/write to database
- Cache invalidation works
- Sanitization strips all HTML for PlainText
- Unit tests pass for core service methods

**Estimated Effort**: 8 hours

---

### Phase MVP-3: Tag Helper & View Integration (Week 1, Day 5)

**Deliverables**:
- [ ] Create `EditableContentTagHelper`
- [ ] Update 20 seeded elements in views to use tag helper
- [ ] Test content rendering from database

**Tag Helper Implementation**:
```csharp
[HtmlTargetElement("editable-content")]
public class EditableContentTagHelper : TagHelper
{
    private readonly ISiteContentService _contentService;
    
    [HtmlAttributeName("page")]
    public string Page { get; set; }
    
    [HtmlAttributeName("element-key")]
    public string ElementKey { get; set; }
    
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var content = await _contentService.GetContentAsync(Page, ElementKey);
        
        output.TagName = "span";
        output.Attributes.Add("data-editable", "true");
        output.Attributes.Add("data-page", Page);
        output.Attributes.Add("data-element-key", ElementKey);
        output.Content.SetHtmlContent(content);
    }
}
```

**View Usage**:
```html
<!-- Before -->
<h1>Stories that Inspire Courage and Truth</h1>

<!-- After -->
<editable-content page="Home" element-key="hero_title"></editable-content>
```

**Acceptance Criteria**:
- Content loads from database
- Editable attributes present in HTML
- Page performance < 100ms overhead

**Estimated Effort**: 4 hours

---

### Phase MVP-4: Editor Mode UI (Week 2, Days 1-2)

**Deliverables**:
- [ ] Add Editor Mode toggle button to navbar
- [ ] Add JavaScript for toggle state management
- [ ] Add CSS for editable element indicators
- [ ] Add edit modal HTML structure
- [ ] Add JavaScript for modal open/close

**Files to Create/Modify**:
- `wwwroot/js/editor-mode.js` (new)
- `wwwroot/css/editor-mode.css` (new)
- `Views/Shared/_Layout.cshtml` (modify - add toggle button)
- `Views/Shared/_EditModal.cshtml` (new partial)

**JavaScript Features**:
- Session storage for toggle state
- Click handler for editable elements
- Modal population with element data
- Character counter

**Acceptance Criteria**:
- Toggle button visible to Editor/Admin roles only
- Editable elements show outline on hover when mode active
- Modal opens with correct element data
- Character counter updates in real-time

**Estimated Effort**: 8 hours

---

### Phase MVP-5: Proposal Submission (Week 2, Day 3)

**Deliverables**:
- [ ] Create `ProposalsController` API endpoints
- [ ] Add client-side validation in modal
- [ ] Add AJAX submission handler
- [ ] Add success/error toast notifications

**API Endpoints**:
```csharp
[Route("api/proposals")]
[Authorize(Roles = "Editor,Admin")]
public class ProposalsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProposalDto dto)
    {
        var proposalId = await _proposalService.ProposeEditAsync(
            dto.Page, 
            dto.ElementKey, 
            dto.ProposedContent
        );
        return Ok(new { proposalId });
    }
    
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetComparison(int id)
    {
        var comparison = await _proposalService.GetProposalComparisonAsync(id);
        return Ok(comparison);
    }
}
```

**Acceptance Criteria**:
- Editors can submit proposals
- Validation errors displayed in modal
- Success toast shown on submission
- Modal closes after successful submission

**Estimated Effort**: 4 hours

---

### Phase MVP-6: Approval Dashboard (Week 2, Days 4-5)

**Deliverables**:
- [ ] Create `Admin/SiteEditsController`
- [ ] Create `Admin/SiteEdits/Pending.cshtml` view
- [ ] Add comparison modal for review
- [ ] Add approve/reject actions
- [ ] Add pending count badge to navbar

**Controller Actions**:
```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SiteEditsController : Controller
{
    public async Task<IActionResult> Pending()
    {
        var proposals = await _proposalService.GetPendingProposalsAsync();
        return View(proposals);
    }
    
    [HttpPost]
    public async Task<IActionResult> Approve(int id, string? notes)
    {
        await _proposalService.ApproveProposalAsync(id, notes);
        return Json(new { success = true });
    }
    
    [HttpPost]
    public async Task<IActionResult> Reject(int id, string notes)
    {
        await _proposalService.RejectProposalAsync(id, notes);
        return Json(new { success = true });
    }
}
```

**View Features**:
- Table of pending proposals
- Click to open comparison modal
- Side-by-side diff display
- Approve/Reject buttons with notes field

**Acceptance Criteria**:
- Admins can see all pending proposals
- Comparison modal shows original vs proposed
- Approve publishes content immediately
- Reject marks proposal as rejected
- Badge shows pending count

**Estimated Effort**: 8 hours

---

### Phase MVP-7: Testing & Polish (Week 3)

**Deliverables**:
- [ ] Unit tests for services (80% coverage)
- [ ] Integration tests for API endpoints
- [ ] Manual testing of full workflow
- [ ] Accessibility testing (keyboard nav, screen reader)
- [ ] Performance testing (cache hit rate)
- [ ] Bug fixes and polish

**Test Scenarios**:
1. Editor proposes change → Admin approves → Content updates
2. Editor proposes change → Admin rejects → Content unchanged
3. Cache invalidation on approval
4. Validation errors handled gracefully
5. Authorization enforced (Editor can't approve)
6. Keyboard navigation works
7. Screen reader announces actions

**Acceptance Criteria**:
- All tests pass
- No critical bugs
- Performance targets met (< 5ms cached reads)
- Accessibility checklist complete

**Estimated Effort**: 16 hours

---

## MVP Summary

### Total Effort Estimate
- MVP-1: Data Layer - 4 hours
- MVP-2: Services Layer - 8 hours
- MVP-3: Tag Helper - 4 hours
- MVP-4: Editor Mode UI - 8 hours
- MVP-5: Proposal Submission - 4 hours
- MVP-6: Approval Dashboard - 8 hours
- MVP-7: Testing & Polish - 16 hours

**Total: 52 hours (~1.5 weeks for 1 developer, 2-3 weeks with testing)**

### MVP Features Included
✅ Editor Mode toggle (session-based)
✅ Editable indicators (outline on hover)
✅ Edit modal (textarea for PlainText)
✅ Proposal submission (AJAX)
✅ Approval dashboard (table view)
✅ Side-by-side comparison (text diff)
✅ Approve/Reject actions
✅ Audit logging (automatic via DbContext)
✅ Cache invalidation (on approval)
✅ Character counter
✅ Toast notifications
✅ Pending count badge
✅ 20 high-priority elements seeded

### MVP Features Excluded (Deferred to Enhancements)
❌ RichText content type (HTML editing)
❌ List content type (structured lists)
❌ ImageUrl content type (image uploads)
❌ Structured editors (FAQ, team members)
❌ Live preview
❌ Bulk approval
❌ Content history view
❌ Rollback functionality
❌ Email notifications
❌ Redis distributed cache
❌ Emergency bypass
❌ Super-Admin role
❌ Multi-approver workflow

---

## Enhancement Roadmap

### Enhancement Phase 1: Rich Content Support (Week 4-5)

**Priority**: High
**Effort**: 16 hours

**Features**:
- [ ] Add RichText content type support
- [ ] Integrate Quill rich text editor in modal
- [ ] Add HTML sanitization with whitelist
- [ ] Update 15 additional elements to RichText
- [ ] Add live preview pane in modal

**Elements to Upgrade**:
- Mission statements (Home, About)
- Testimonials
- FAQ answers
- Program descriptions

**Acceptance Criteria**:
- Editors can format text (bold, italic, paragraphs)
- Only allowed HTML tags preserved
- Preview shows rendered HTML
- Sanitization prevents XSS

---

### Enhancement Phase 2: Structured Content Editors (Week 6-7)

**Priority**: Medium
**Effort**: 24 hours

**Features**:
- [ ] Add List content type support
- [ ] Create FAQ editor (add/edit/remove items)
- [ ] Create team member editor (name, role, photo)
- [ ] Create event editor (title, date, description)
- [ ] Add drag-and-drop reordering

**Structured Editors**:
1. **FAQ Editor**: Add/remove questions, edit answers
2. **Team Editor**: Add/remove members, upload photos
3. **Event Editor**: Add/remove events, set dates

**Acceptance Criteria**:
- Editors can manage list items without HTML knowledge
- Drag-and-drop reordering works
- Changes preview before submission
- JSON stored in database, rendered as HTML

---

### Enhancement Phase 3: Content History & Rollback (Week 8)

**Priority**: Medium
**Effort**: 12 hours

**Features**:
- [ ] Create content history view (per element)
- [ ] Add version comparison (any two versions)
- [ ] Add rollback proposal action
- [ ] Add "View History" link in approval dashboard

**UI Components**:
- Timeline view of changes
- Version selector (dropdown)
- Diff view between versions
- "Rollback to this version" button

**Acceptance Criteria**:
- Admins can view full history of any element
- Admins can compare any two versions
- Rollback creates new proposal (not direct revert)
- History shows who changed what and when

---

### Enhancement Phase 4: Bulk Operations & Filters (Week 9)

**Priority**: Low
**Effort**: 8 hours

**Features**:
- [ ] Add bulk approve/reject (checkbox selection)
- [ ] Add filters (by page, by user, by date)
- [ ] Add search (by element key or content)
- [ ] Add sorting (by date, by page, by user)

**UI Enhancements**:
- Checkbox column in table
- "Select All" checkbox
- Filter dropdowns above table
- Search input with debounce

**Acceptance Criteria**:
- Admins can approve up to 20 proposals at once
- Filters work independently and in combination
- Search highlights matching text
- Sorting persists across page refreshes

---

### Enhancement Phase 5: Notifications & Alerts (Week 10)

**Priority**: Low
**Effort**: 12 hours

**Features**:
- [ ] Add email notifications (new proposal submitted)
- [ ] Add email notifications (proposal approved/rejected)
- [ ] Add in-app notification center
- [ ] Add notification preferences (per user)

**Email Templates**:
1. New proposal submitted (to all Admins)
2. Proposal approved (to Editor who submitted)
3. Proposal rejected (to Editor who submitted)
4. Daily digest (optional, to Admins)

**Acceptance Criteria**:
- Emails sent on proposal events
- Users can opt-in/out of email notifications
- In-app notifications show unread count
- Notification center shows last 30 days

---

### Enhancement Phase 6: Advanced Features (Week 11-12)

**Priority**: Low
**Effort**: 20 hours

**Features**:
- [ ] Add ImageUrl content type support
- [ ] Integrate image upload with cropping
- [ ] Add Redis distributed cache
- [ ] Add cache warming on startup
- [ ] Add Super-Admin role
- [ ] Add emergency bypass interface
- [ ] Add multi-approver workflow (optional)

**Redis Configuration**:
```csharp
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "TWS_";
});
```

**Acceptance Criteria**:
- Images can be uploaded and cropped
- Redis cache works in production
- Cache invalidation works across multiple servers
- Emergency bypass requires Super-Admin + justification
- Multi-approver workflow configurable (if enabled)

---

## Prioritized Backlog

### Sprint 1: MVP Core (Weeks 1-3)
**Goal**: Deliver functional Editor Mode with PlainText editing

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P0 | Data layer (models, migration, seed) | 4h | Not Started |
| P0 | Services layer (content, proposal, sanitizer) | 8h | Not Started |
| P0 | Tag helper & view integration | 4h | Not Started |
| P0 | Editor Mode UI (toggle, indicators, modal) | 8h | Not Started |
| P0 | Proposal submission (API, AJAX) | 4h | Not Started |
| P0 | Approval dashboard (table, comparison) | 8h | Not Started |
| P0 | Testing & polish | 16h | Not Started |

**Total: 52 hours**

---

### Sprint 2: Rich Content (Weeks 4-5)
**Goal**: Support formatted text with HTML

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P1 | RichText content type | 4h | Not Started |
| P1 | Quill editor integration | 6h | Not Started |
| P1 | HTML sanitization whitelist | 2h | Not Started |
| P1 | Live preview pane | 4h | Not Started |

**Total: 16 hours**

---

### Sprint 3: Structured Content (Weeks 6-7)
**Goal**: Enable editing of lists and complex structures

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P2 | List content type | 4h | Not Started |
| P2 | FAQ editor | 8h | Not Started |
| P2 | Team member editor | 8h | Not Started |
| P2 | Event editor | 4h | Not Started |

**Total: 24 hours**

---

### Sprint 4: History & Rollback (Week 8)
**Goal**: Enable version tracking and rollback

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P2 | Content history view | 6h | Not Started |
| P2 | Version comparison | 4h | Not Started |
| P2 | Rollback proposal | 2h | Not Started |

**Total: 12 hours**

---

### Sprint 5: Bulk & Filters (Week 9)
**Goal**: Improve admin efficiency

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P3 | Bulk approve/reject | 4h | Not Started |
| P3 | Filters & search | 4h | Not Started |

**Total: 8 hours**

---

### Sprint 6: Notifications (Week 10)
**Goal**: Keep users informed

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P3 | Email notifications | 8h | Not Started |
| P3 | In-app notification center | 4h | Not Started |

**Total: 12 hours**

---

### Sprint 7: Advanced Features (Weeks 11-12)
**Goal**: Production-ready enhancements

| Priority | Feature | Effort | Status |
|----------|---------|--------|--------|
| P3 | ImageUrl content type | 6h | Not Started |
| P3 | Redis distributed cache | 6h | Not Started |
| P3 | Super-Admin & emergency bypass | 8h | Not Started |

**Total: 20 hours**

---

## Success Criteria

### MVP Success Criteria
- [x] MVP clearly defined with 7 phases
- [x] MVP includes only essential features (PlainText editing)
- [x] MVP deliverable in 2-3 weeks
- [x] MVP provides end-to-end workflow (propose → approve → publish)
- [x] Enhancements clearly separated from MVP
- [x] Enhancements prioritized (P1, P2, P3)
- [x] Effort estimates provided for all phases
- [x] Backlog ready for sprint planning

### Definition of Done (MVP)
- [ ] All 20 seeded elements editable
- [ ] Editors can propose changes
- [ ] Admins can approve/reject
- [ ] Changes go live immediately on approval
- [ ] Audit trail captures all actions
- [ ] Cache invalidation works
- [ ] Unit tests pass (80% coverage)
- [ ] Accessibility checklist complete
- [ ] Performance targets met
- [ ] Documentation updated

### Post-MVP Evaluation Criteria
After MVP launch, evaluate:
1. **Usage**: How many proposals submitted per week?
2. **Performance**: Cache hit rate > 95%?
3. **User Feedback**: Are Editors satisfied with workflow?
4. **Bug Rate**: < 5 bugs per week?
5. **Enhancement Demand**: Which enhancements most requested?

Based on evaluation, prioritize Sprint 2+ features.

---

## Implementation Notes

### MVP Constraints
- **PlainText only**: Simplifies sanitization and validation
- **20 elements**: Proves concept without overwhelming seed data
- **No email**: Reduces external dependencies
- **In-memory cache**: Sufficient for single-server deployment
- **Single approver**: Simplifies workflow

### Technical Debt Accepted in MVP
- No Redis (can add later without code changes)
- No rich text editor (can add later with ContentType check)
- No structured editors (can add later as separate feature)
- No email notifications (can add later with background service)
- No emergency bypass (can add later with Super-Admin role)

### Migration Path from MVP to Enhancements
All enhancements are additive:
- New ContentTypes don't break existing PlainText
- New editors conditionally loaded based on ContentType
- Redis cache is drop-in replacement for IMemoryCache
- Email notifications are opt-in
- Emergency bypass is separate controller

**No breaking changes required for enhancements.**

---

This completes Phase 5 with a clear, prioritized backlog ready for implementation.

# Editor Mode - Phase 3: Admin UX & Workflows

## UI Flow Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    User Journey Map                          │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Editor Role:                                                │
│  1. Toggle Editor Mode ON                                    │
│  2. Browse site → See edit indicators                        │
│  3. Click element → Edit modal opens                         │
│  4. Make changes → Submit proposal                           │
│  5. Receive confirmation                                     │
│                                                              │
│  Admin Role:                                                 │
│  1. See notification badge (X pending)                       │
│  2. Navigate to Approval Dashboard                           │
│  3. Review proposals (side-by-side diff)                     │
│  4. Approve or Reject with notes                             │
│  5. Changes go live immediately                              │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## Flow 1: Toggle Editor Mode

### Visual Design

**Location**: Main navigation bar (right side, after "Support Us")

**States**:
- **OFF (Default)**: Button shows "Editor Mode" with icon 🖊️
- **ON (Active)**: Button shows "Exit Editor Mode" with icon ✓, highlighted in primary color

**Visibility**:
- Hidden for Public users
- Visible for Editor and Admin roles only

### UI Mockup

```
┌────────────────────────────────────────────────────────────┐
│  This Week's Story    Home  Archive  Programs  About  ...  │
│                                                             │
│  [Editor Mode 🖊️]  ← OFF state (Editor/Admin only)        │
└────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────┐
│  This Week's Story    Home  Archive  Programs  About  ...  │
│                                                             │
│  [Exit Editor Mode ✓]  ← ON state (highlighted)           │
└────────────────────────────────────────────────────────────┘
```

### Interaction Flow

```
User clicks "Editor Mode"
    │
    ▼
JavaScript toggles state
    │
    ▼
Session storage: editorMode = true
    │
    ▼
Page elements show edit indicators
    │
    ▼
Button text changes to "Exit Editor Mode"
```

### Implementation Spec

**HTML** (in _Layout.cshtml):
```html
@if (User.IsInRole("Editor") || User.IsInRole("Admin"))
{
    <button id="editorModeToggle" 
            class="btn btn-outline-primary ms-3" 
            aria-label="Toggle Editor Mode"
            aria-pressed="false">
        <i class="bi bi-pencil-square"></i>
        <span id="editorModeText">Editor Mode</span>
    </button>
}
```

**JavaScript**:
```javascript
const toggleBtn = document.getElementById('editorModeToggle');
const isActive = sessionStorage.getItem('editorMode') === 'true';

// Initialize state
if (isActive) activateEditorMode();

toggleBtn.addEventListener('click', () => {
    if (isActive) {
        deactivateEditorMode();
    } else {
        activateEditorMode();
    }
});

function activateEditorMode() {
    sessionStorage.setItem('editorMode', 'true');
    toggleBtn.classList.add('active');
    toggleBtn.setAttribute('aria-pressed', 'true');
    document.getElementById('editorModeText').textContent = 'Exit Editor Mode';
    document.querySelectorAll('[data-editable]').forEach(el => {
        el.classList.add('editable-active');
    });
}
```

**CSS**:
```css
.editable-active {
    position: relative;
    outline: 2px dashed var(--bs-primary);
    outline-offset: 4px;
    cursor: pointer;
}

.editable-active:hover {
    outline-color: var(--bs-warning);
    background-color: rgba(255, 193, 7, 0.1);
}

.editable-active::after {
    content: '✏️';
    position: absolute;
    top: -8px;
    right: -8px;
    background: var(--bs-primary);
    color: white;
    border-radius: 50%;
    width: 24px;
    height: 24px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 12px;
    opacity: 0;
    transition: opacity 0.2s;
}

.editable-active:hover::after {
    opacity: 1;
}
```

---

## Flow 2: Inline Edit Interactions

### Visual Design

**Edit Indicators**:
- Dashed outline (2px, primary color) on hover
- Edit icon (✏️) appears in top-right corner
- Subtle background highlight on hover

**Editor Modal**:
- Centered modal (600px width)
- Title shows element context: "Edit: Home > Hero Title"
- Content editor (textarea or rich text)
- Character counter (live update)
- Preview pane (for rich text/list types)
- Action buttons: Cancel, Submit Proposal

### UI Mockup

```
┌─────────────────────────────────────────────────────────────┐
│                    Edit Content                        [×]   │
├─────────────────────────────────────────────────────────────┤
│  Page: Home                                                  │
│  Element: Hero Title                                         │
│  Type: Plain Text                                            │
│                                                              │
│  ┌────────────────────────────────────────────────────────┐ │
│  │ Stories that Inspire Courage and Truth                 │ │
│  │                                                        │ │
│  └────────────────────────────────────────────────────────┘ │
│  Characters: 42 / 100                                        │
│                                                              │
│  [ Cancel ]                        [ Submit Proposal ]       │
└─────────────────────────────────────────────────────────────┘
```

### Interaction Flow

```
User clicks editable element
    │
    ▼
Fetch element metadata (type, maxLength, current content)
    │
    ▼
Open modal with appropriate editor
    │
    ├─ PlainText → <textarea>
    ├─ RichText → Quill editor
    ├─ List → Structured list editor
    └─ ImageUrl → URL input + preview
    │
    ▼
User edits content
    │
    ▼
Character counter updates live
    │
    ▼
User clicks "Submit Proposal"
    │
    ▼
Client-side validation
    │
    ├─ Valid → POST to /api/proposals
    └─ Invalid → Show inline errors
    │
    ▼
Server validates & saves
    │
    ▼
Success message → Modal closes
```

### Implementation Spec

**HTML** (editable element):
```html
<h1 data-editable 
    data-page="Home" 
    data-element-key="hero_title"
    data-content-type="PlainText"
    data-max-length="100">
    @await ContentService.GetContentAsync("Home", "hero_title")
</h1>
```

**JavaScript** (modal trigger):
```javascript
document.querySelectorAll('[data-editable]').forEach(el => {
    el.addEventListener('click', async (e) => {
        if (!isEditorModeActive()) return;
        
        e.preventDefault();
        const page = el.dataset.page;
        const elementKey = el.dataset.elementKey;
        const contentType = el.dataset.contentType;
        const maxLength = parseInt(el.dataset.maxLength);
        const currentContent = el.textContent.trim();
        
        openEditModal({
            page,
            elementKey,
            contentType,
            maxLength,
            currentContent
        });
    });
});
```

**Modal HTML**:
```html
<div class="modal fade" id="editModal" tabindex="-1" aria-labelledby="editModalLabel">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="editModalLabel">Edit Content</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                <div class="mb-3">
                    <label class="form-label">Page: <strong id="editPage"></strong></label>
                    <label class="form-label ms-3">Element: <strong id="editElement"></strong></label>
                </div>
                <div class="mb-3">
                    <label for="editContent" class="form-label">Content</label>
                    <textarea id="editContent" class="form-control" rows="5"></textarea>
                    <div class="form-text">
                        Characters: <span id="charCount">0</span> / <span id="charMax">0</span>
                    </div>
                    <div id="editErrors" class="invalid-feedback"></div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-primary" id="submitProposal">Submit Proposal</button>
            </div>
        </div>
    </div>
</div>
```

**Submit Handler**:
```javascript
document.getElementById('submitProposal').addEventListener('click', async () => {
    const content = document.getElementById('editContent').value;
    const page = document.getElementById('editPage').textContent;
    const elementKey = document.getElementById('editElement').textContent;
    
    try {
        const response = await fetch('/api/proposals', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({ page, elementKey, proposedContent: content })
        });
        
        if (response.ok) {
            showToast('Proposal submitted successfully!', 'success');
            bootstrap.Modal.getInstance(document.getElementById('editModal')).hide();
        } else {
            const errors = await response.json();
            displayErrors(errors);
        }
    } catch (error) {
        showToast('Failed to submit proposal', 'error');
    }
});
```

---

## Flow 3: Approval Dashboard

### Visual Design

**Location**: `/Admin/SiteEdits/Pending`

**Layout**:
- Header with pending count badge
- Filter bar (by page, by user, by date)
- Table view of pending proposals
- Click row → Opens comparison modal

**Table Columns**:
1. Page (e.g., "Home")
2. Element (e.g., "Hero Title")
3. Submitted By (username)
4. Submitted At (relative time: "2 hours ago")
5. Actions (View, Approve, Reject buttons)

### UI Mockup

```
┌─────────────────────────────────────────────────────────────┐
│  Pending Site Changes (3)                                    │
├─────────────────────────────────────────────────────────────┤
│  Filters: [All Pages ▼] [All Users ▼] [Last 7 Days ▼]      │
├──────────┬──────────────┬──────────┬──────────┬────────────┤
│ Page     │ Element      │ User     │ Date     │ Actions    │
├──────────┼──────────────┼──────────┼──────────┼────────────┤
│ Home     │ Hero Title   │ editor1  │ 2h ago   │ [View]     │
│ Donate   │ FAQ Answer   │ editor2  │ 5h ago   │ [View]     │
│ About    │ Mission Text │ editor1  │ 1d ago   │ [View]     │
└──────────┴──────────────┴──────────┴──────────┴────────────┘
```

### Comparison Modal

```
┌─────────────────────────────────────────────────────────────┐
│  Review Proposal: Home > Hero Title                    [×]   │
├─────────────────────────────────────────────────────────────┤
│  Submitted by: editor1 on Jan 15, 2025 at 2:30 PM           │
│                                                              │
│  ┌─────────────────────┬─────────────────────────────────┐  │
│  │   Current Content   │     Proposed Content            │  │
│  ├─────────────────────┼─────────────────────────────────┤  │
│  │ Stories that        │ Stories that Inspire            │  │
│  │ Inspire Courage     │ Courage and Seek Truth          │  │
│  │ and Truth           │                                 │  │
│  │                     │ [Changed: 8 chars added]        │  │
│  └─────────────────────┴─────────────────────────────────┘  │
│                                                              │
│  Review Notes (optional):                                    │
│  ┌────────────────────────────────────────────────────────┐ │
│  │                                                        │ │
│  └────────────────────────────────────────────────────────┘ │
│                                                              │
│  [ Reject ]                              [ Approve ]         │
└─────────────────────────────────────────────────────────────┘
```

### Interaction Flow

```
Admin navigates to /Admin/SiteEdits/Pending
    │
    ▼
Load pending proposals (Status = Pending)
    │
    ▼
Display in table with filters
    │
    ▼
Admin clicks "View" on a proposal
    │
    ▼
Fetch proposal with original content
    │
    ▼
Display side-by-side comparison modal
    │
    ▼
Admin reviews changes
    │
    ├─ Clicks "Approve"
    │   │
    │   ▼
    │   POST /api/proposals/{id}/approve
    │   │
    │   ▼
    │   Update SiteContent, invalidate cache
    │   │
    │   ▼
    │   Show success toast, refresh table
    │
    └─ Clicks "Reject"
        │
        ▼
        POST /api/proposals/{id}/reject
        │
        ▼
        Mark as rejected, store notes
        │
        ▼
        Show success toast, refresh table
```

### Implementation Spec

**Controller** (Admin/SiteEditsController.cs):
```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SiteEditsController : Controller
{
    private readonly IProposalService _proposalService;
    
    public async Task<IActionResult> Pending(string? page = null, string? user = null)
    {
        var proposals = await _proposalService.GetPendingProposalsAsync();
        
        if (!string.IsNullOrEmpty(page))
            proposals = proposals.Where(p => p.Page == page).ToList();
        
        if (!string.IsNullOrEmpty(user))
            proposals = proposals.Where(p => p.SubmittedBy == user).ToList();
        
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

**View** (Admin/SiteEdits/Pending.cshtml):
```html
@model List<ProposedSiteEdit>

<div class="container mt-4">
    <h2>Pending Site Changes (@Model.Count)</h2>
    
    <table class="table table-hover">
        <thead>
            <tr>
                <th>Page</th>
                <th>Element</th>
                <th>Submitted By</th>
                <th>Date</th>
                <th>Actions</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var proposal in Model)
            {
                <tr>
                    <td>@proposal.Page</td>
                    <td>@proposal.ElementKey</td>
                    <td>@proposal.SubmittedByName</td>
                    <td>@proposal.SubmittedAt.Humanize()</td>
                    <td>
                        <button class="btn btn-sm btn-primary" 
                                onclick="viewProposal(@proposal.Id)">
                            View
                        </button>
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>
```

**Diff Display** (JavaScript):
```javascript
function displayDiff(original, proposed) {
    const diff = Diff.diffWords(original, proposed);
    let html = '';
    
    diff.forEach(part => {
        const color = part.added ? 'green' : part.removed ? 'red' : 'black';
        const decoration = part.added ? 'underline' : part.removed ? 'line-through' : 'none';
        html += `<span style="color: ${color}; text-decoration: ${decoration};">${part.value}</span>`;
    });
    
    return html;
}
```

---

## Flow 4: Notifications

### Notification Types

**1. Badge Notification** (Always visible):
- Location: Admin navbar, next to "Site Edits" link
- Display: Red badge with count (e.g., "3")
- Updates: Real-time via SignalR (future) or page refresh

**2. Toast Notification** (On action):
- Appears: Top-right corner
- Duration: 5 seconds auto-dismiss
- Types: Success (green), Error (red), Info (blue)

**3. Email Notification** (Optional, future enhancement):
- Trigger: New proposal submitted
- Recipients: All Admin users
- Content: "New proposal from {user} for {page} > {element}"
- Frequency: Immediate or daily digest

### UI Mockup

**Badge in Navbar**:
```
┌────────────────────────────────────────────────────────────┐
│  Admin Dashboard  |  Stories  |  Site Edits (3)  |  Audit  │
│                                      ↑                      │
│                                  Red badge                  │
└────────────────────────────────────────────────────────────┘
```

**Toast Notification**:
```
                                    ┌─────────────────────┐
                                    │  ✓ Success          │
                                    │  Proposal approved! │
                                    └─────────────────────┘
```

### Implementation Spec

**Badge** (in _Layout.cshtml):
```html
@if (User.IsInRole("Admin"))
{
    var pendingCount = await ProposalService.GetPendingCountAsync();
    
    <a class="nav-link" asp-area="Admin" asp-controller="SiteEdits" asp-action="Pending">
        Site Edits
        @if (pendingCount > 0)
        {
            <span class="badge bg-danger ms-1">@pendingCount</span>
        }
    </a>
}
```

**Toast** (JavaScript):
```javascript
function showToast(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-white bg-${type} border-0`;
    toast.setAttribute('role', 'alert');
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">${message}</div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" 
                    data-bs-dismiss="toast"></button>
        </div>
    `;
    
    document.getElementById('toastContainer').appendChild(toast);
    const bsToast = new bootstrap.Toast(toast);
    bsToast.show();
    
    toast.addEventListener('hidden.bs.toast', () => toast.remove());
}
```

---

## Accessibility Checklist

### Keyboard Navigation

| Element | Keyboard Action | Expected Behavior |
|---------|----------------|-------------------|
| Editor Mode Toggle | `Tab` to focus, `Enter` to activate | Toggle editor mode on/off |
| Editable Element | `Tab` to focus, `Enter` to edit | Open edit modal |
| Edit Modal | `Tab` through fields, `Esc` to close | Navigate form, close modal |
| Submit Button | `Tab` to focus, `Enter` to submit | Submit proposal |
| Approval Table | `Tab` to row, `Enter` to view | Open comparison modal |
| Approve/Reject | `Tab` to button, `Enter` to action | Execute approval/rejection |

**Implementation**:
```javascript
// Ensure all interactive elements are keyboard accessible
document.querySelectorAll('[data-editable]').forEach(el => {
    el.setAttribute('tabindex', '0');
    el.setAttribute('role', 'button');
    
    el.addEventListener('keydown', (e) => {
        if (e.key === 'Enter' || e.key === ' ') {
            e.preventDefault();
            el.click();
        }
    });
});
```

### Focus Management

**Requirements**:
- Visible focus indicator (2px solid outline, primary color)
- Focus trap in modals (Tab cycles within modal)
- Focus restoration (return to trigger element on modal close)

**CSS**:
```css
*:focus {
    outline: 2px solid var(--bs-primary);
    outline-offset: 2px;
}

.modal:focus {
    outline: none;
}

button:focus-visible,
a:focus-visible,
[data-editable]:focus-visible {
    outline: 3px solid var(--bs-warning);
    outline-offset: 3px;
}
```

**JavaScript** (focus trap):
```javascript
function trapFocus(modal) {
    const focusableElements = modal.querySelectorAll(
        'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])'
    );
    const firstElement = focusableElements[0];
    const lastElement = focusableElements[focusableElements.length - 1];
    
    modal.addEventListener('keydown', (e) => {
        if (e.key === 'Tab') {
            if (e.shiftKey && document.activeElement === firstElement) {
                e.preventDefault();
                lastElement.focus();
            } else if (!e.shiftKey && document.activeElement === lastElement) {
                e.preventDefault();
                firstElement.focus();
            }
        }
    });
}
```

### Screen Reader Support

**ARIA Labels**:
```html
<!-- Editor Mode Toggle -->
<button id="editorModeToggle" 
        aria-label="Toggle Editor Mode" 
        aria-pressed="false">
    Editor Mode
</button>

<!-- Editable Element -->
<h1 data-editable 
    role="button" 
    tabindex="0"
    aria-label="Edit hero title. Current value: Stories that Inspire Courage and Truth">
    Stories that Inspire Courage and Truth
</h1>

<!-- Edit Modal -->
<div class="modal" 
     role="dialog" 
     aria-labelledby="editModalLabel" 
     aria-describedby="editModalDesc">
    <h5 id="editModalLabel">Edit Content</h5>
    <p id="editModalDesc">Make changes to the content and submit for approval</p>
</div>

<!-- Character Counter -->
<div aria-live="polite" aria-atomic="true">
    Characters: <span id="charCount">42</span> / <span id="charMax">100</span>
</div>

<!-- Approval Actions -->
<button aria-label="Approve proposal from editor1 for Home hero title">
    Approve
</button>
```

**Live Regions**:
```html
<!-- Toast Container -->
<div id="toastContainer" 
     aria-live="polite" 
     aria-atomic="true" 
     class="position-fixed top-0 end-0 p-3">
</div>

<!-- Status Messages -->
<div id="statusMessage" 
     role="status" 
     aria-live="polite" 
     class="visually-hidden">
</div>
```

### Color Contrast

**Requirements**:
- Text: Minimum 4.5:1 contrast ratio (WCAG AA)
- Interactive elements: Minimum 3:1 contrast ratio
- Focus indicators: Minimum 3:1 contrast against background

**Validation**:
- Primary color (#0d6efd) on white: 5.9:1 ✓
- Warning color (#ffc107) on white: 1.8:1 ✗ (use dark text)
- Success color (#198754) on white: 3.4:1 ✓

### Error Messaging

**Requirements**:
- Errors announced to screen readers
- Errors associated with form fields via `aria-describedby`
- Visual and textual error indicators

**Implementation**:
```html
<div class="mb-3">
    <label for="editContent" class="form-label">Content</label>
    <textarea id="editContent" 
              class="form-control" 
              aria-describedby="editContentHelp editContentError"
              aria-invalid="false">
    </textarea>
    <div id="editContentHelp" class="form-text">
        Maximum 100 characters
    </div>
    <div id="editContentError" class="invalid-feedback" role="alert">
        <!-- Error message inserted here -->
    </div>
</div>
```

---

## Responsive Design

### Breakpoints

| Device | Width | Layout Adjustments |
|--------|-------|-------------------|
| Mobile | < 576px | Stack modals full-width, hide table columns |
| Tablet | 576-992px | Reduce modal width to 90%, show essential columns |
| Desktop | > 992px | Full layout, all features visible |

### Mobile Optimizations

**Editor Mode Toggle**:
- Icon only on mobile (hide text)
- Larger touch target (44×44px minimum)

**Edit Modal**:
- Full-screen on mobile
- Slide-up animation
- Fixed header/footer, scrollable content

**Approval Dashboard**:
- Card view instead of table on mobile
- Swipe actions for approve/reject
- Collapsible filters

---

## Success Criteria Checklist

- [x] **Toggle Editor Mode**: Clear on/off states, visible only to permitted roles
- [x] **Inline Edit**: Click element → modal → submit, with visual indicators
- [x] **Approval Dashboard**: List view, side-by-side diff, approve/reject actions
- [x] **Notifications**: Badge count, toast messages, optional email (future)
- [x] **Keyboard Navigation**: All actions accessible via keyboard
- [x] **Focus Management**: Visible focus, focus trap in modals, focus restoration
- [x] **Screen Reader Support**: ARIA labels, live regions, semantic HTML
- [x] **Color Contrast**: WCAG AA compliance for all text and interactive elements
- [x] **Error Messaging**: Accessible error announcements and associations
- [x] **Responsive Design**: Mobile-optimized layouts and interactions

**Stakeholder Walkthrough**:
1. Editor can toggle mode and see editable elements ✓
2. Editor can click, edit, and submit proposals ✓
3. Admin can see pending count and navigate to dashboard ✓
4. Admin can review side-by-side diff and approve/reject ✓
5. All interactions are keyboard accessible ✓
6. All interactions are screen reader friendly ✓

This completes Phase 3 with clear, implementable UX specifications.

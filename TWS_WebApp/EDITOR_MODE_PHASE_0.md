# Editor Mode - Phase 0: Discovery & Scope

## Product Brief

### Overview
Editor Mode is a content management feature that allows authorized users to edit static website content directly through the browser interface without modifying code. This system enables non-technical administrators to propose changes to page text, which are then reviewed and approved by senior administrators before going live.

### Core Features

#### 1. Inline Editing Interface
- **Toggle Activation**: Admin users with editor permissions can activate "Editor Mode" via a button in the navigation bar
- **Visual Indicators**: When active, editable regions display subtle visual cues (outline/icon overlay)
- **Click-to-Edit**: Clicking an editable region opens an appropriate editor (text input, rich text editor, or structured form)
- **Real-time Preview**: Changes are visible immediately in the editor but not saved until submitted

#### 2. Proposal & Approval Workflow
- **Change Submission**: Editors submit proposed changes which are stored as pending
- **Review Dashboard**: Main admins access a dedicated dashboard showing all pending changes
- **Side-by-Side Comparison**: Review interface displays original vs. proposed content
- **Approval Actions**: Admins can approve (publish immediately) or reject (with optional feedback)
- **Change History**: Track who proposed changes, when, and approval status

#### 3. Content Storage Model
- **Dynamic Content Retrieval**: Views fetch content from database instead of hardcoded text
- **Caching Strategy**: Memory cache for performance (invalidated on approval)
- **Structured Storage**: Content organized by Page, ElementKey, and ContentType
- **Version Tracking**: Maintain modification history with timestamps and user attribution

#### 4. Structured Content Editors
- **Plain Text**: Simple text input for headings, labels, short descriptions
- **Rich Text (HTML Subset)**: Sanitized HTML editor for paragraphs with formatting
- **List Items**: Specialized editors for FAQ items, team members, programs
- **Character Limits**: Enforced constraints per element type

### User Roles
- **Editor**: Can propose changes to editable content
- **Admin**: Can propose changes AND approve/reject proposals
- **Public**: No access to Editor Mode features

### Success Criteria
- Editors can identify and modify all designated content areas
- Proposed changes are safely stored without affecting live site
- Admins can review and approve changes within 2 clicks
- Approved changes appear immediately on the live site
- All changes are audited with user and timestamp information

---

## Editable Elements Inventory

### Page: Home (/)

| Element ID | Section | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|---------|--------------|-----------------|------------|--------------|-------|
| `home_hero_title` | Hero | Plain Text | "Stories that Inspire Courage and Truth" | 100 | No | Main headline |
| `home_hero_subtitle` | Hero | Plain Text | "Stories from our past, for our present, guiding our future" | 150 | No | Subheadline |
| `home_weekly_section_title` | This Week's Story | Plain Text | "This Week's Story" | 50 | No | Section header |
| `home_mission_title` | Our Mission | Plain Text | "Our Mission" | 50 | No | Section header |
| `home_mission_text` | Our Mission | Rich Text | "We research, write, and present creative stories..." | 500 | Yes (p, strong, em) | Mission statement |
| `home_programs_title` | Programs | Plain Text | "Programs That Bring American History to Life" | 100 | No | Section header |
| `home_programs_program1_title` | Programs | Plain Text | "A Vision of Liberty" | 80 | No | Program card title |
| `home_programs_program1_desc` | Programs | Plain Text | "Description for \"A Vision of Liberty\"" | 200 | No | Program card description |
| `home_programs_program2_title` | Programs | Plain Text | "Program 2" | 80 | No | Program card title |
| `home_programs_program2_desc` | Programs | Plain Text | "Description for program 2" | 200 | No | Program card description |
| `home_programs_program3_title` | Programs | Plain Text | "Program 3" | 80 | No | Program card title |
| `home_programs_program3_desc` | Programs | Plain Text | "Description for program 3" | 200 | No | Program card description |
| `home_testimonial_title` | Testimonials | Plain Text | "What People Are Saying" | 80 | No | Section header |
| `home_testimonial_quote` | Testimonials | Rich Text | "This is a testimonial from a listener/reader..." | 500 | Yes (p, strong, em) | Testimonial text |
| `home_testimonial_author` | Testimonials | Plain Text | "This Week's Story Listener" | 100 | No | Attribution |
| `home_testimonial_stat` | Testimonials | Rich Text | "Reaching <strong>listeners in over 100 countries</strong>" | 150 | Yes (strong) | Statistics text |
| `home_footer_newsletter_title` | Footer | Plain Text | "Subscribe to our newsletter" | 80 | No | Newsletter section title |
| `home_footer_newsletter_desc` | Footer | Plain Text | "Join our mailing list to receive weekly updates..." | 300 | No | Newsletter description |
| `home_footer_social_title` | Footer | Plain Text | "Follow us on social media" | 80 | No | Social section title |
| `home_footer_social_desc` | Footer | Plain Text | "If you enjoy This Week's Story and would like to stay up-to-date..." | 400 | No | Social description |
| `home_footer_donate_title` | Footer | Plain Text | "Support us with a donation" | 80 | No | Donate section title |
| `home_footer_donate_desc` | Footer | Plain Text | "Your contributions help us bring free, research-based stories..." | 300 | No | Donate description |

### Page: About Us (/Home/AboutUs)

| Element ID | Section | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|---------|--------------|-----------------|------------|--------------|-------|
| `about_hero_title` | Hero | Plain Text | "About This Week's Story" | 100 | No | Main headline |
| `about_hero_subtitle` | Hero | Plain Text | "Researching, writing, and presenting stories..." | 150 | No | Subheadline |
| `about_mission_title` | Mission | Plain Text | "Our Mission" | 50 | No | Section header |
| `about_mission_text` | Mission | Plain Text | "Research, write, and present creative stories..." | 500 | No | Mission statement |
| `about_vision_title` | Vision | Plain Text | "Our Vision" | 50 | No | Section header |
| `about_vision_text` | Vision | Plain Text | "To share stories that connect people with timeless lessons..." | 500 | No | Vision statement |
| `about_story_title` | Our Story | Plain Text | "Our Story" | 50 | No | Section header |
| `about_story_text1` | Our Story | Rich Text | "<strong>This Week's Story</strong> began with a passion..." | 800 | Yes (p, strong, em) | History paragraph 1 |
| `about_story_text2` | Our Story | Rich Text | "By combining research-based history with creative presentation..." | 800 | Yes (p, strong, em) | History paragraph 2 |
| `about_team_title` | Team | Plain Text | "Meet the Team" | 50 | No | Section header |
| `about_values_title` | Core Values | Plain Text | "Our Core Values" | 50 | No | Section header |
| `about_values_truth_title` | Core Values | Plain Text | "Truth" | 30 | No | Value title |
| `about_values_truth_desc` | Core Values | Plain Text | "Grounding every story in research and accuracy." | 150 | No | Value description |
| `about_values_courage_title` | Core Values | Plain Text | "Courage" | 30 | No | Value title |
| `about_values_courage_desc` | Core Values | Plain Text | "Highlighting examples of bravery from history and scripture." | 150 | No | Value description |
| `about_values_connection_title` | Core Values | Plain Text | "Connection" | 30 | No | Value title |
| `about_values_connection_desc` | Core Values | Plain Text | "Making history and faith accessible to all audiences." | 150 | No | Value description |
| `about_cta_title` | Call to Action | Plain Text | "Be Part of Our Story" | 80 | No | CTA header |
| `about_cta_subtitle` | Call to Action | Plain Text | "Explore the archive, join our programs, or support us..." | 200 | No | CTA description |

### Page: Donate (/Donate)

| Element ID | Section | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|---------|--------------|-----------------|------------|--------------|-------|
| `donate_hero_title` | Hero | Plain Text | "Support This Week's Story" | 100 | No | Main headline |
| `donate_hero_subtitle` | Hero | Plain Text | "Help us share stories that inspire courage and truth." | 150 | No | Subheadline |
| `donate_why_title` | Why Donate | Plain Text | "Why Donate?" | 50 | No | Section header |
| `donate_why_intro` | Why Donate | Plain Text | "Your support allows us to share research-based stories..." | 300 | No | Introduction text |
| `donate_widget_title` | Donation Widget | Plain Text | "Make a Donation" | 50 | No | Widget header |
| `donate_widget_desc` | Donation Widget | Plain Text | "Your support brings history to life for students..." | 400 | No | Widget description |
| `donate_faq_title` | FAQ | Plain Text | "Frequently Asked Questions" | 80 | No | Section header |

### Page: Donate - Goals Accordion (Structured List)

| Element ID | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|--------------|-----------------|------------|--------------|-------|
| `donate_goal_local_title` | Plain Text | "Strengthen Our Local & National Presence" | 100 | No | Accordion header |
| `donate_goal_local_items` | List (HTML) | "Expand radio partnerships...\nPut on programs..." | 1000 | Yes (ul, li) | Bullet list |
| `donate_goal_international_title` | Plain Text | "Share Stories Beyond Borders" | 100 | No | Accordion header |
| `donate_goal_international_items` | List (HTML) | "Build a stronger online presence..." | 1000 | Yes (ul, li) | Bullet list |
| `donate_goal_operations_title` | Plain Text | "Keep Our Lights On" | 100 | No | Accordion header |
| `donate_goal_operations_items` | List (HTML) | "Cover core costs like staffing..." | 1000 | Yes (ul, li) | Bullet list |

### Page: Donate - FAQ Accordion (Structured List)

| Element ID | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|--------------|-----------------|------------|--------------|-------|
| `donate_faq_tax_question` | Plain Text | "Are my donations tax-deductible?" | 150 | No | FAQ question |
| `donate_faq_tax_answer` | Rich Text | "Yes! This Week's Story and Every.org..." | 800 | Yes (p, strong, em) | FAQ answer |
| `donate_faq_how_question` | Plain Text | "How are donations used?" | 150 | No | FAQ question |
| `donate_faq_how_answer` | Rich Text | "Donations will be allocated to three main areas..." | 800 | Yes (p, strong, em) | FAQ answer |
| `donate_faq_recurring_question` | Plain Text | "Can I manage or cancel a recurring donation?" | 150 | No | FAQ question |
| `donate_faq_recurring_answer` | Rich Text | "Absolutely! Once a donation is made..." | 800 | Yes (p, strong, em) | FAQ answer |
| `donate_faq_match_question` | Plain Text | "Does This Week's Story accept employer-matched gifts?" | 150 | No | FAQ question |
| `donate_faq_match_answer` | Rich Text | "Yes! Many companies offer donation-matching programs..." | 800 | Yes (p, strong, em) | FAQ answer |
| `donate_faq_designate_question` | Plain Text | "Can I designate how my donation is used?" | 150 | No | FAQ question |
| `donate_faq_designate_answer` | Rich Text | "While we deeply appreciate donor intentions..." | 800 | Yes (p, strong, em) | FAQ answer |

### Page: Programs & Events (/Programs)

| Element ID | Section | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|---------|--------------|-----------------|------------|--------------|-------|
| `programs_hero_title` | Hero | Plain Text | "Programs & Events" | 100 | No | Main headline |
| `programs_hero_subtitle` | Hero | Plain Text | "Engaging communities with stories that inspire..." | 150 | No | Subheadline |
| `programs_overview_title` | Programs Overview | Plain Text | "Our Programs" | 50 | No | Section header |
| `programs_program1_title` | Programs | Plain Text | "A Vision of Liberty" | 80 | No | Program card title |
| `programs_program1_desc` | Programs | Plain Text | "An interactive history experience highlighting..." | 300 | No | Program description |
| `programs_program2_title` | Programs | Plain Text | "Radio & Online Broadcasts" | 80 | No | Program card title |
| `programs_program2_desc` | Programs | Plain Text | "Weekly stories aired across the U.S. and streamed..." | 300 | No | Program description |
| `programs_program3_title` | Programs | Plain Text | "Educational Partnerships" | 80 | No | Program card title |
| `programs_program3_desc` | Programs | Plain Text | "Collaborations with schools and community groups..." | 300 | No | Program description |
| `programs_featured_title` | Featured Event | Plain Text | "Featured Event" | 50 | No | Section header |
| `programs_featured_event_title` | Featured Event | Plain Text | "Vision of Liberty" | 80 | No | Event title |
| `programs_featured_event_date` | Featured Event | Plain Text | "Saturday, May 17, 2025 • Blythe, CA" | 100 | No | Event date/location |
| `programs_featured_event_desc` | Featured Event | Plain Text | "Short text describing the featured program" | 500 | No | Event description |
| `programs_upcoming_title` | Upcoming Events | Plain Text | "Upcoming Events" | 50 | No | Section header |
| `programs_cta_title` | Call to Action | Plain Text | "Get Involved" | 80 | No | CTA header |
| `programs_cta_subtitle` | Call to Action | Plain Text | "Be part of the mission — join our programs..." | 200 | No | CTA description |

### Page: Programs - Upcoming Events (Structured List)

| Element ID | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|--------------|-----------------|------------|--------------|-------|
| `programs_upcoming_event1_title` | Plain Text | "Upcoming Event 1" | 80 | No | Event title |
| `programs_upcoming_event1_date` | Plain Text | "July 12, 2025 • Online" | 100 | No | Event date/location |
| `programs_upcoming_event1_desc` | Plain Text | "Description of first upcoming event." | 300 | No | Event description |
| `programs_upcoming_event2_title` | Plain Text | "Upcoming Event 2" | 80 | No | Event title |
| `programs_upcoming_event2_date` | Plain Text | "August 5, 2025 • Blythe, CA" | 100 | No | Event date/location |
| `programs_upcoming_event2_desc` | Plain Text | "Description of second upcoming event." | 300 | No | Event description |
| `programs_upcoming_event3_title` | Plain Text | "Upcoming Event 3" | 80 | No | Event title |
| `programs_upcoming_event3_date` | Plain Text | "September 14–20, 2025 • Online" | 100 | No | Event date/location |
| `programs_upcoming_event3_desc` | Plain Text | "Description of third upcoming event." | 300 | No | Event description |

### Page: About Us - Team Members (Structured List)

| Element ID | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|--------------|-----------------|------------|--------------|-------|
| `about_team_member1_name` | Plain Text | "Barbara Steiner" | 80 | No | Team member name |
| `about_team_member1_role` | Plain Text | "Executive Director, Story Researcher and Writer..." | 150 | No | Team member role |
| `about_team_member1_photo` | Image URL | "https://placehold.co/300x300" | 500 | No | Photo URL |
| `about_team_member2_name` | Plain Text | "Barb Wuertz" | 80 | No | Team member name |
| `about_team_member2_role` | Plain Text | "Curriculum Director and Writer" | 150 | No | Team member role |
| `about_team_member2_photo` | Image URL | "https://placehold.co/300x300" | 500 | No | Photo URL |
| *(Continue for all 10 team members)* | | | | | |

### Global Elements (All Pages)

| Element ID | Section | Content Type | Current Content | Max Length | HTML Allowed | Notes |
|------------|---------|--------------|-----------------|------------|--------------|-------|
| `global_nav_brand` | Navigation | Plain Text | "This Week's Story" | 50 | No | Brand name in navbar |
| `global_footer_copyright` | Footer | Plain Text | "© 2025 - This Week's Story" | 100 | No | Copyright text |

---

## Acceptance Criteria

### Content Type Specifications

#### Plain Text
- No HTML tags allowed
- Line breaks preserved as `\n`
- Character limit enforced on input
- XSS sanitization applied
- Example: Hero titles, section headers, labels

#### Rich Text (HTML Subset)
- Allowed tags: `<p>`, `<strong>`, `<em>`, `<br>`
- All other tags stripped during sanitization
- Character limit includes HTML tags
- Preview shows rendered HTML
- Example: Mission statements, testimonials, FAQ answers

#### List (HTML)
- Allowed tags: `<ul>`, `<ol>`, `<li>`
- Nested lists supported (max 2 levels)
- Character limit includes HTML tags
- Preview shows rendered list
- Example: Donation goals, FAQ items

#### Image URL
- Must be valid URL format
- Supports relative paths (`/uploads/...`) or absolute URLs
- File type validation (jpg, jpeg, png, gif, webp)
- Optional: Image preview in editor
- Example: Team member photos

### Editor Mode Behavior

#### Activation
- "Editor Mode" toggle button visible only to users with `Editor` or `Admin` role
- Toggle state persists during session (not across page reloads)
- Visual indicator in navbar when Editor Mode is active

#### Visual Indicators
- Editable elements show subtle outline on hover (2px dashed border, primary color)
- Small edit icon appears in top-right corner of element on hover
- Non-editable content has no visual indicators

#### Editing Interface
- Click on editable element opens modal or inline editor
- Editor type matches content type (text input, textarea, rich text editor)
- Character counter shows remaining characters
- "Cancel" button discards changes and closes editor
- "Propose Change" button submits change for approval

#### Change Submission
- Proposed changes stored in `ProposedSiteEdits` table
- Original content remains unchanged on live site
- User receives confirmation message after submission
- Editor can continue editing other elements

### Admin Review Dashboard

#### Access
- Accessible via `/Admin/SiteEdits` route
- Visible only to users with `Admin` role
- Badge in admin navbar shows count of pending changes

#### Review Interface
- List view shows all pending changes with filters (page, date, user)
- Click on item opens side-by-side comparison view
- Left panel: Original content
- Right panel: Proposed content
- Diff highlighting for text changes

#### Approval Actions
- "Approve" button publishes change immediately
- "Reject" button marks change as rejected (optional feedback field)
- Bulk actions: Approve/reject multiple changes at once
- Audit log records all approval/rejection actions

### Performance Requirements
- Content cache invalidation on approval (< 1 second)
- Editor Mode toggle response time (< 200ms)
- Change submission response time (< 500ms)
- Page load time with cached content (< 100ms overhead)

### Security Requirements
- All user input sanitized before storage
- HTML subset strictly enforced for rich text
- Authorization checks on all editor endpoints
- CSRF protection on all POST requests
- Audit trail for all content changes

---

## Summary

This Phase 0 document establishes:
- **78 editable elements** across 5 pages
- **4 content types** with specific validation rules
- **Clear acceptance criteria** for each feature component
- **Performance and security requirements**

Next phases will implement the database schema, backend API, frontend editor interface, and approval workflow based on this specification.

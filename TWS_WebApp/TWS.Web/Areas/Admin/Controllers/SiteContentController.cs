using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWS.Web.Services;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Editor")]
    public class SiteContentController : Controller
    {
        private readonly ISiteContentService _contentService;
        private readonly IContentSanitizer _sanitizer;
        private readonly IProposalService _proposalService;

        public SiteContentController(ISiteContentService contentService, IContentSanitizer sanitizer, IProposalService proposalService)
        {
            _contentService = contentService;
            _sanitizer = sanitizer;
            _proposalService = proposalService;
        }

        public async Task<IActionResult> Index(string? page = null)
        {
            var content = string.IsNullOrEmpty(page) 
                ? await _contentService.GetAllContentAsync() 
                : (await _contentService.GetAllContentAsync()).Where(c => c.Page == page).ToList();
            
            ViewBag.SelectedPage = page;
            return View(content);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var content = await _contentService.GetSiteContentAsync(id);
            if (content == null) return NotFound();
            return View(content);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string newContent)
        {
            var content = await _contentService.GetSiteContentAsync(id);
            if (content == null) return NotFound();

            if (!_sanitizer.Validate(newContent, content.ContentType, content.MaxLength, out var errors))
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);
                return View(content);
            }

            var sanitized = _sanitizer.Sanitize(newContent, content.ContentType);
            await _contentService.UpdateContentAsync(id, sanitized, User.Identity?.Name ?? "Unknown");
            TempData["Success"] = "Content updated successfully.";
            return RedirectToAction(nameof(Index), new { page = content.Page });
        }

        [HttpPost]
        public async Task<IActionResult> QuickEdit([FromBody] QuickEditRequest request)
        {
            var content = await _contentService.GetSiteContentAsync(request.Page, request.ElementKey);
            if (content == null)
                return Json(new { success = false, error = "Content not found" });

            if (!_sanitizer.Validate(request.NewContent, content.ContentType, content.MaxLength, out var errors))
                return Json(new { success = false, error = string.Join(", ", errors) });

            // Admins can update directly, Editors create proposals
            if (User.IsInRole("Admin"))
            {
                var sanitized = _sanitizer.Sanitize(request.NewContent, content.ContentType);
                await _contentService.UpdateContentAsync(content.Id, sanitized, User.Identity?.Name ?? "Unknown");
                return Json(new { success = true, message = "Content updated successfully." });
            }
            else
            {
                try
                {
                    await _proposalService.ProposeEditAsync(request.Page, request.ElementKey, request.NewContent);
                    return Json(new { success = true, message = "Proposal submitted for review." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, error = ex.Message });
                }
            }
        }
    }

    public class QuickEditRequest
    {
        public string Page { get; set; } = string.Empty;
        public string ElementKey { get; set; } = string.Empty;
        public string NewContent { get; set; } = string.Empty;
    }
}

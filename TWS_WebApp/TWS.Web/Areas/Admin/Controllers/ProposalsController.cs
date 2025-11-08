using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWS.Web.Services;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Editor")]
    public class ProposalsController : Controller
    {
        private readonly IProposalService _proposalService;

        public ProposalsController(IProposalService proposalService)
        {
            _proposalService = proposalService;
        }

        public async Task<IActionResult> Index()
        {
            var proposals = await _proposalService.GetPendingProposalsAsync();
            return View(proposals);
        }

        public async Task<IActionResult> Review(int id)
        {
            var proposal = await _proposalService.GetProposalAsync(id);
            if (proposal == null) return NotFound();
            return View(proposal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id, string? reviewNotes)
        {
            try
            {
                await _proposalService.ApproveProposalAsync(id, reviewNotes);
                TempData["Success"] = "Proposal approved successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id, string reviewNotes)
        {
            try
            {
                await _proposalService.RejectProposalAsync(id, reviewNotes);
                TempData["Success"] = "Proposal rejected.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

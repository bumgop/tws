using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Services
{
    public class ProposalService : IProposalService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IContentSanitizer _sanitizer;
        private readonly ISiteContentService _contentService;
        private readonly ILogger<ProposalService> _logger;

        public ProposalService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IContentSanitizer sanitizer,
            ISiteContentService contentService,
            ILogger<ProposalService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _sanitizer = sanitizer;
            _contentService = contentService;
            _logger = logger;
        }

        public async Task<int> ProposeEditAsync(string page, string elementKey, string proposedContent)
        {
            var siteContent = await _context.SiteContent
                .FirstOrDefaultAsync(sc => sc.Page == page && sc.ElementKey == elementKey);

            if (siteContent == null)
                throw new InvalidOperationException($"Content not found: {page}:{elementKey}");

            // Validate first
            if (!_sanitizer.Validate(proposedContent, siteContent.ContentType, siteContent.MaxLength, out var errors))
            {
                throw new InvalidOperationException($"Validation failed: {string.Join(", ", errors)}");
            }

            // Sanitize content
            var sanitized = _sanitizer.Sanitize(proposedContent, siteContent.ContentType);

            // Double-check after sanitization
            if (!_sanitizer.Validate(sanitized, siteContent.ContentType, siteContent.MaxLength, out errors))
            {
                throw new InvalidOperationException($"Validation failed: {string.Join(", ", errors)}");
            }

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;

            var proposal = new ProposedSiteEdit
            {
                Page = page,
                ElementKey = elementKey,
                ProposedContent = sanitized,
                SubmittedBy = userId ?? "unknown",
                SubmittedByName = userName,
                SubmittedAt = DateTime.UtcNow,
                Status = ProposalStatus.Pending,
                SiteContentId = siteContent.Id
            };

            _context.ProposedSiteEdits.Add(proposal);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Proposal {ProposalId} created by {User} for {Page}:{ElementKey}",
                proposal.Id, userName, page, elementKey);

            return proposal.Id;
        }

        public async Task<List<ProposedSiteEdit>> GetPendingProposalsAsync()
        {
            return await _context.ProposedSiteEdits
                .Include(p => p.SiteContent)
                .Where(p => p.Status == ProposalStatus.Pending)
                .OrderByDescending(p => p.SubmittedAt)
                .ToListAsync();
        }

        public async Task<ProposedSiteEdit?> GetProposalAsync(int proposalId)
        {
            return await _context.ProposedSiteEdits
                .Include(p => p.SiteContent)
                .FirstOrDefaultAsync(p => p.Id == proposalId);
        }

        public async Task ApproveProposalAsync(int proposalId, string? reviewNotes = null)
        {
            var proposal = await _context.ProposedSiteEdits
                .Include(p => p.SiteContent)
                .FirstOrDefaultAsync(p => p.Id == proposalId);

            if (proposal == null)
                throw new InvalidOperationException($"Proposal {proposalId} not found");

            if (proposal.Status != ProposalStatus.Pending)
                throw new InvalidOperationException($"Proposal {proposalId} is not pending");

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;

            // Create log entry
            var logEntry = new SiteContentLog
            {
                Page = proposal.Page,
                ElementKey = proposal.ElementKey,
                Action = "Approved",
                OldContent = proposal.SiteContent.Content,
                NewContent = proposal.ProposedContent,
                ActorUserId = userId,
                ActorUserName = userName,
                Timestamp = DateTime.UtcNow,
                ProposalId = proposalId,
                Version = proposal.SiteContent.Version + 1
            };
            _context.SiteContentLogs.Add(logEntry);

            // Update site content
            proposal.SiteContent.Content = proposal.ProposedContent;
            proposal.SiteContent.LastModified = DateTime.UtcNow;
            proposal.SiteContent.ModifiedBy = userId;
            proposal.SiteContent.Version++;

            // Mark proposal as approved
            proposal.Status = ProposalStatus.Approved;
            proposal.ReviewedBy = userId;
            proposal.ReviewedByName = userName;
            proposal.ReviewedAt = DateTime.UtcNow;
            proposal.ReviewNotes = reviewNotes;

            await _context.SaveChangesAsync();

            // Invalidate cache
            _contentService.InvalidateCache(proposal.Page, proposal.ElementKey);

            _logger.LogInformation("Proposal {ProposalId} approved by {User}", proposalId, userName);
        }

        public async Task RejectProposalAsync(int proposalId, string reviewNotes)
        {
            var proposal = await _context.ProposedSiteEdits
                .FirstOrDefaultAsync(p => p.Id == proposalId);

            if (proposal == null)
                throw new InvalidOperationException($"Proposal {proposalId} not found");

            if (proposal.Status != ProposalStatus.Pending)
                throw new InvalidOperationException($"Proposal {proposalId} is not pending");

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;

            // Create log entry
            var logEntry = new SiteContentLog
            {
                Page = proposal.Page,
                ElementKey = proposal.ElementKey,
                Action = "Rejected",
                OldContent = null,
                NewContent = proposal.ProposedContent,
                ActorUserId = userId,
                ActorUserName = userName,
                Timestamp = DateTime.UtcNow,
                ProposalId = proposalId,
                Version = 0
            };
            _context.SiteContentLogs.Add(logEntry);

            // Mark proposal as rejected
            proposal.Status = ProposalStatus.Rejected;
            proposal.ReviewedBy = userId;
            proposal.ReviewedByName = userName;
            proposal.ReviewedAt = DateTime.UtcNow;
            proposal.ReviewNotes = reviewNotes;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Proposal {ProposalId} rejected by {User}", proposalId, userName);
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await _context.ProposedSiteEdits
                .CountAsync(p => p.Status == ProposalStatus.Pending);
        }
    }
}

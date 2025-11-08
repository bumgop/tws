using TWS.Web.Models;

namespace TWS.Web.Services
{
    public interface IProposalService
    {
        Task<int> ProposeEditAsync(string page, string elementKey, string proposedContent);
        Task<List<ProposedSiteEdit>> GetPendingProposalsAsync();
        Task<ProposedSiteEdit?> GetProposalAsync(int proposalId);
        Task ApproveProposalAsync(int proposalId, string? reviewNotes = null);
        Task RejectProposalAsync(int proposalId, string reviewNotes);
        Task<int> GetPendingCountAsync();
    }
}

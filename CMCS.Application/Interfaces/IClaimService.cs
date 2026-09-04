using CMCS.Domain.Entities;

namespace CMCS.Application.Interfaces;

public interface IClaimService
{
    Task<Claim> CreateClaimAsync(string lecturerId, decimal hoursWorked, decimal hourlyRate, string notes);
    Task<IEnumerable<Claim>> GetPendingClaimsAsync();
    Task<IEnumerable<Claim>> GetApprovedClaimsAsync();
    Task ApproveClaimAsync(int claimId);
    Task RejectClaimAsync(int claimId);
    Task BulkApproveAsync(IEnumerable<int> claimIds);
    Task BulkRejectAsync(IEnumerable<int> claimIds);
}

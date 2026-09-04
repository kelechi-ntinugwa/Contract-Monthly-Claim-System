using CMCS.Domain.Entities;

namespace CMCS.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(int? claimId, string userId, string userName, string action, string details);
    Task<IEnumerable<AuditLog>> GetLogsForClaimAsync(int claimId);
    Task<IEnumerable<AuditLog>> GetAllLogsAsync();
}

using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMCS.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _db;
    private readonly ILogger<AuditService> _logger;

    public AuditService(AppDbContext db, ILogger<AuditService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task LogAsync(int? claimId, string userId, string userName, string action, string details)
    {
        try
        {
            var log = new AuditLog
            {
                ClaimId = claimId,
                UserId = userId,
                UserName = userName,
                Action = action,
                Details = details,
                Timestamp = DateTime.UtcNow,
                IpAddress = "127.0.0.1"
            };

            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
            _logger.LogInformation("AuditLog created: {Action} by {UserName} for Claim #{ClaimId}", action, userName, claimId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create audit log for action: {Action}", action);
        }
    }

    public async Task<IEnumerable<AuditLog>> GetLogsForClaimAsync(int claimId)
    {
        return await _db.AuditLogs
            .Where(a => a.ClaimId == claimId)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetAllLogsAsync()
    {
        return await _db.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(100)
            .ToListAsync();
    }
}

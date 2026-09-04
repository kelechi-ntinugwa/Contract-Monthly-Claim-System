using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace CMCS.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _claimRepository;
    private readonly IAuditService _auditService;
    private readonly ILogger<ClaimService> _logger;

    public ClaimService(IClaimRepository claimRepository, IAuditService auditService, ILogger<ClaimService> logger)
    {
        _claimRepository = claimRepository;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<Claim> CreateClaimAsync(string lecturerId, decimal hoursWorked, decimal hourlyRate, string notes)
    {
        try
        {
            _logger.LogInformation("Creating claim for LecturerId: {LecturerId}, Hours: {Hours}, Rate: {Rate}", lecturerId, hoursWorked, hourlyRate);
            
            var claim = new Claim
            {
                LecturerId = lecturerId,
                HoursWorked = hoursWorked,
                HourlyRate = hourlyRate,
                Notes = notes,
                Status = ClaimStatus.Pending,
                CreatedDate = DateTime.UtcNow
            };

            claim.CalculateTotal();

            // Simple OCR validation simulation: flag if hours > 40 or rate > R500
            if (hoursWorked > 40 || hourlyRate > 500)
            {
                claim.IsFlaggedByOCR = true;
                claim.OCRNote = "High volume/rate detected. Cross-verify attached document.";
            }

            await _claimRepository.AddAsync(claim);
            await _auditService.LogAsync(claim.Id, lecturerId, "Lecturer", "Claim Created", $"Submitted claim for {hoursWorked} hrs @ R{hourlyRate} (Total: R{claim.TotalAmount})");

            _logger.LogInformation("Successfully created claim {ClaimId}", claim.Id);
            return claim;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating claim for LecturerId: {LecturerId}", lecturerId);
            throw;
        }
    }

    public async Task<IEnumerable<Claim>> GetPendingClaimsAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving pending claims.");
            return await _claimRepository.GetByStatusAsync(ClaimStatus.Pending);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending claims.");
            throw;
        }
    }

    public async Task<IEnumerable<Claim>> GetApprovedClaimsAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving approved claims.");
            return await _claimRepository.GetByStatusAsync(ClaimStatus.Approved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving approved claims.");
            throw;
        }
    }

    public async Task ApproveClaimAsync(int claimId)
    {
        try
        {
            _logger.LogInformation("Approving claim {ClaimId}", claimId);
            var claim = await _claimRepository.GetByIdAsync(claimId);
            if (claim == null)
            {
                _logger.LogWarning("Claim {ClaimId} not found for approval.", claimId);
                throw new ArgumentException("Claim not found", nameof(claimId));
            }

            claim.Status = ClaimStatus.Approved;
            await _claimRepository.UpdateAsync(claim);
            await _auditService.LogAsync(claim.Id, "Manager", "Academic Manager", "Claim Approved", $"Approved claim #{claim.Id} payout of R{claim.TotalAmount:N2}");

            _logger.LogInformation("Claim {ClaimId} approved.", claimId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving claim {ClaimId}", claimId);
            throw;
        }
    }

    public async Task RejectClaimAsync(int claimId)
    {
        try
        {
            _logger.LogInformation("Rejecting claim {ClaimId}", claimId);
            var claim = await _claimRepository.GetByIdAsync(claimId);
            if (claim == null)
            {
                _logger.LogWarning("Claim {ClaimId} not found for rejection.", claimId);
                throw new ArgumentException("Claim not found", nameof(claimId));
            }

            claim.Status = ClaimStatus.Rejected;
            await _claimRepository.UpdateAsync(claim);
            await _auditService.LogAsync(claim.Id, "Manager", "Academic Manager", "Claim Rejected", $"Rejected claim #{claim.Id}");

            _logger.LogInformation("Claim {ClaimId} rejected.", claimId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting claim {ClaimId}", claimId);
            throw;
        }
    }

    public async Task BulkApproveAsync(IEnumerable<int> claimIds)
    {
        foreach (var id in claimIds)
        {
            if (id > 0)
            {
                await ApproveClaimAsync(id);
            }
        }
    }

    public async Task BulkRejectAsync(IEnumerable<int> claimIds)
    {
        foreach (var id in claimIds)
        {
            if (id > 0)
            {
                await RejectClaimAsync(id);
            }
        }
    }
}

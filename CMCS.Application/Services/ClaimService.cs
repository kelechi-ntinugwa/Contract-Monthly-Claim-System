using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Domain.Enums;

namespace CMCS.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _claimRepository;

    public ClaimService(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task<Claim> CreateClaimAsync(string lecturerId, decimal hoursWorked, decimal hourlyRate, string notes)
    {
        var claim = new Claim
        {
            LecturerId = lecturerId,
            HoursWorked = hoursWorked,
            HourlyRate = hourlyRate,
            Notes = notes,
            Status = ClaimStatus.Pending,
            CreatedDate = DateTime.UtcNow
        };

        // Calculates the TotalAmount based on HoursWorked and HourlyRate
        claim.CalculateTotal();

        await _claimRepository.AddAsync(claim);
        return claim;
    }

    public async Task<IEnumerable<Claim>> GetPendingClaimsAsync()
    {
        return await _claimRepository.GetByStatusAsync(ClaimStatus.Pending);
    }

    public async Task<IEnumerable<Claim>> GetApprovedClaimsAsync()
    {
        return await _claimRepository.GetByStatusAsync(ClaimStatus.Approved);
    }

    public async Task ApproveClaimAsync(int claimId)
    {
        var claim = await _claimRepository.GetByIdAsync(claimId);
        if (claim == null)
            throw new ArgumentException("Claim not found", nameof(claimId));

        claim.Status = ClaimStatus.Approved;
        await _claimRepository.UpdateAsync(claim);
    }

    public async Task RejectClaimAsync(int claimId)
    {
        var claim = await _claimRepository.GetByIdAsync(claimId);
        if (claim == null)
            throw new ArgumentException("Claim not found", nameof(claimId));

        claim.Status = ClaimStatus.Rejected;
        await _claimRepository.UpdateAsync(claim);
    }
}

using CMCS.Domain.Entities;
using CMCS.Domain.Enums;

namespace CMCS.Application.Interfaces;

public interface IClaimRepository
{
    Task AddAsync(Claim claim);
    Task<Claim?> GetByIdAsync(int id);
    Task<IEnumerable<Claim>> GetByStatusAsync(ClaimStatus status);
    Task UpdateAsync(Claim claim);
}

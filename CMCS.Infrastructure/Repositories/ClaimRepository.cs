using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Domain.Enums;
using CMCS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly AppDbContext _context;

    public ClaimRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Claim claim)
    {
        await _context.Claims.AddAsync(claim);
        await _context.SaveChangesAsync();
    }

    public async Task<Claim?> GetByIdAsync(int id)
    {
        return await _context.Claims
            .Include(c => c.Lecturer)
            .Include(c => c.Documents)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Claim>> GetByStatusAsync(ClaimStatus status)
    {
        return await _context.Claims
            .Include(c => c.Lecturer)
            .Where(c => c.Status == status)
            .ToListAsync();
    }

    public async Task UpdateAsync(Claim claim)
    {
        _context.Claims.Update(claim);
        await _context.SaveChangesAsync();
    }
}

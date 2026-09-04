using CMCS.Domain.Entities;

namespace CMCS.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> ExportClaimsToCsvAsync(IEnumerable<Claim> claims);
    Task<string> GenerateHtmlReportAsync(IEnumerable<Claim> claims);
}

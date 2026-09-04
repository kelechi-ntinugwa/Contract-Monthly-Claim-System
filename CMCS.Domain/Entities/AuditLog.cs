namespace CMCS.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public int? ClaimId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // e.g. "Claim Created", "Claim Approved", "Bulk Approved", "Exported CSV"
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = "127.0.0.1";

    public virtual Claim? Claim { get; set; }
}

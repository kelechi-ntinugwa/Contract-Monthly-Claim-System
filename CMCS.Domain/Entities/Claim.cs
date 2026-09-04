using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMCS.Domain.Enums;

namespace CMCS.Domain.Entities;

public class Claim
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string LecturerId { get; set; } = string.Empty;

    [ForeignKey(nameof(LecturerId))]
    public ApplicationUser? Lecturer { get; set; }

    [Required]
    [Range(0.1, 1000)]
    public decimal HoursWorked { get; set; }

    [Required]
    [Range(1, 10000)]
    public decimal HourlyRate { get; set; }

    public decimal TotalAmount { get; private set; }

    public string Notes { get; set; } = string.Empty;

    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ICollection<Document>? Documents { get; set; }
    public ICollection<AuditLog>? AuditLogs { get; set; }

    public bool IsFlaggedByOCR { get; set; } = false;
    public string OCRNote { get; set; } = string.Empty;

    public void CalculateTotal()
    {
        TotalAmount = HoursWorked * HourlyRate;
    }
}

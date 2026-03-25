using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Domain.Entities;

public class Document
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ClaimId { get; set; }

    [ForeignKey(nameof(ClaimId))]
    public Claim? Claim { get; set; }

    [Required]
    public string FileName { get; set; } = string.Empty;

    [Required]
    public string FilePath { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using CMCS.Application.Attributes;

namespace CMCS.Application.ViewModels;

public class CreateClaimViewModel
{
    [Required]
    [Range(0.1, 1000, ErrorMessage = "Hours worked must be greater than 0.")]
    public decimal HoursWorked { get; set; }

    [Required]
    [Range(1, 10000, ErrorMessage = "Hourly rate must be greater than 0.")]
    public decimal HourlyRate { get; set; }

    public string Notes { get; set; } = string.Empty;

    // The uploaded supporting document
    [Required(ErrorMessage = "Please upload a supporting document.")]
    [AllowedExtensions(new string[] { ".pdf", ".docx", ".xlsx" })]
    [MaxFileSize(5 * 1024 * 1024)] // 5MB limit
    public IFormFile File { get; set; } = null!;
}

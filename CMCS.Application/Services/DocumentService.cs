using CMCS.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMCS.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly ILogger<DocumentService> _logger;
    private readonly string[] _allowedExtensions = { ".pdf", ".docx", ".xlsx" };
    private const int MaxFileSize = 5 * 1024 * 1024; // 5MB

    public DocumentService(ILogger<DocumentService> logger)
    {
        _logger = logger;
    }

    public async Task<string> UploadFileAsync(IFormFile file, string webRootPath)
    {
        try
        {
            _logger.LogInformation("Starting file upload process.");
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null.", nameof(file));

            if (file.Length > MaxFileSize)
                throw new ArgumentException("File size exceeds the 5MB limit.", nameof(file));

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                throw new ArgumentException($"File type {extension} is not allowed.", nameof(file));

            string uploadsFolder = Path.Combine(webRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate a unique filename to prevent overwriting
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            _logger.LogInformation("File successfully uploaded as {UniqueFileName}", uniqueFileName);
            return $"/uploads/{uniqueFileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during file upload.");
            throw;
        }
    }
}

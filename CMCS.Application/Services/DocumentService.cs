using CMCS.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CMCS.Application.Services;

public class DocumentService : IDocumentService
{
    public async Task<string> UploadFileAsync(IFormFile file, string webRootPath)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File is empty or null.", nameof(file));

        // Create the uploads directory if it doesn't exist
        string uploadsFolder = Path.Combine(webRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        // Generate a unique filename to prevent overwriting
        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        // Save the file asynchronously
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        // Return the relative path for database storage and retrieval
        return $"/uploads/{uniqueFileName}";
    }
}

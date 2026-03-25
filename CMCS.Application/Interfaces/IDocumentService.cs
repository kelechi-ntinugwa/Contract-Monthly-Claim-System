using Microsoft.AspNetCore.Http;

namespace CMCS.Application.Interfaces;

public interface IDocumentService
{
    Task<string> UploadFileAsync(IFormFile file, string webRootPath);
}

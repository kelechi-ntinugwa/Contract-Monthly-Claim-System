using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Infrastructure.Data;

namespace CMCS.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Document document)
    {
        await _context.Documents.AddAsync(document);
        await _context.SaveChangesAsync();
    }
}

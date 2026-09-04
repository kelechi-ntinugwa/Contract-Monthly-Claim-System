using CMCS.Domain.Entities;

namespace CMCS.Application.Interfaces;

public interface IDocumentRepository
{
    Task AddAsync(Document document);
}

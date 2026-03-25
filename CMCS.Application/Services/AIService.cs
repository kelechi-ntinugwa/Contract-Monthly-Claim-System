using CMCS.Application.Interfaces;

namespace CMCS.Application.Services;

public class AIService : IAIService
{
    public Task<string> AskAsync(string prompt)
    {
        // Placeholder for future AI implementation.
        // E.g., validating claim hours, summarizing notes, or answering user queries.
        return Task.FromResult("This is a placeholder response from the CMCS AI Service. Functionality will be implemented in future phases.");
    }
}

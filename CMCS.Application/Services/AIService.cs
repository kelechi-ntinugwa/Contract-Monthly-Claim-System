using CMCS.Application.Interfaces;

namespace CMCS.Application.Services;

public class AIService : IAIService
{
    public Task<string> AskAsync(string prompt)
    {
        return Task.FromResult("Coming Soon: The AI Assistant feature is currently under development and will be available in a future system update.");
    }
}

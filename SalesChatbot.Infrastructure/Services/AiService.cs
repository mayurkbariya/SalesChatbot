using SalesChatbot.Application.Interfaces;

namespace SalesChatbot.Infrastructure.Services;

public class AiService : IAiService
{
    private readonly IGroqService _groqService;

    public AiService(IGroqService groqService)
    {
        _groqService = groqService;
    }

    public async Task<string> GenerateResponseAsync(string prompt, string context)
    {
        return await _groqService.GenerateResponseAsync(prompt, context);
    }
}

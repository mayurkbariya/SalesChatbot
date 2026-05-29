namespace SalesChatbot.Application.Interfaces;

public interface IAiService
{
    Task<string> GenerateResponseAsync(string prompt, string context);
}

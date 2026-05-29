namespace SalesChatbot.Application.Interfaces;

public interface IGroqService
{
    Task<string> GenerateResponseAsync(string prompt, string context);
}

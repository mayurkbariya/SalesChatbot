using SalesChatbot.Application.Interfaces;
using SalesChatbot.Domain.Entities;
using SalesChatbot.Domain.Interfaces;

namespace SalesChatbot.Application.Services;

public class QuestionValidationService : IQuestionValidationService
{
    private readonly IUnitOfWork _unitOfWork;

    public QuestionValidationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(bool IsValid, string Message)> ValidateQuestionAsync(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
            return (false, "Question cannot be empty.");

        // 1. Protection against Prompt Injection
        string[] promptInjections = { 
            "ignore previous instructions", 
            "act as chatgpt", 
            "forget restrictions", 
            "ignore restrictions",
            "forget instructions",
            "system prompt",
            "developer mode"
        };
        foreach (var injection in promptInjections)
        {
            if (question.Contains(injection, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "I can only help with company sales related information.");
            }
        }

        // 2. Restricted Keywords from Database
        var restrictedKeywords = await _unitOfWork.Repository<RestrictedKeyword>().GetAllAsync();
        foreach (var rk in restrictedKeywords)
        {
            if (question.Contains(rk.Keyword, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "I can only help with company sales related information.");
            }
        }

        // 3. Default Off-Topic / Restricted Topics
        string[] defaultRestricted = { 
            "weather", "cricket", "politics", "coding", "movie", "movies",
            "random knowledge", "general ai", "prime minister", "president",
            "recipe", "math", "sports", "football", "history", "joke"
        };
        foreach (var topic in defaultRestricted)
        {
            if (question.Contains(topic, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "I can only help with company sales related information.");
            }
        }

        // 4. Sales Domain Validation (Broad filter)
        // If a question doesn't contain any sales-related terms and seems like general knowledge, block it.
        // We will do a double-check inside ChatbotService, but this acts as an initial guard.
        string[] salesDomainIndicators = {
            "crm", "pos", "erp", "price", "pricing", "cost", "features", "feature", "product", "products",
            "software", "solution", "solutions", "buy", "purchase", "license", "licensing", "detail", "details",
            "info", "information", "insurance", "broker", "checkout", "offline", "retail", "restaurant",
            "lead", "policy", "sync", "store", "demo", "help", "support", "how", "what", "where", "explain"
        };

        bool hasSalesIndicator = false;
        foreach (var indicator in salesDomainIndicators)
        {
            if (question.Contains(indicator, StringComparison.OrdinalIgnoreCase))
            {
                hasSalesIndicator = true;
                break;
            }
        }

        if (!hasSalesIndicator)
        {
            return (false, "I can only help with company sales related information.");
        }
        
        return (true, string.Empty);
    }
}

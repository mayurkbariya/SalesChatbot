using SalesChatbot.Application.DTOs;
using SalesChatbot.Application.Interfaces;
using SalesChatbot.Domain.Entities;
using SalesChatbot.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SalesChatbot.Application.Services;

public class ChatbotService : IChatbotService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IQuestionValidationService _validationService;
    private readonly IAiService _aiService;

    public ChatbotService(IUnitOfWork unitOfWork, IQuestionValidationService validationService, IAiService aiService)
    {
        _unitOfWork = unitOfWork;
        _validationService = validationService;
        _aiService = aiService;
    }

    public async Task<ChatResponseDto> AskQuestionAsync(ChatRequestDto request, int userId)
    {
        // Use default seeded Guest User (UserId = 1) if userId is 0 or invalid
        if (userId <= 0)
        {
            var guestUser = (await _unitOfWork.Repository<User>().GetAllAsync()).FirstOrDefault(u => u.Email == "guest@saleschatbot.local");
            if (guestUser == null)
            {
                guestUser = new User
                {
                    Name = "Guest User",
                    Email = "guest@saleschatbot.local",
                    PasswordHash = "guestpass",
                    RoleId = 1 // Admin/Default role
                };
                await _unitOfWork.Repository<User>().AddAsync(guestUser);
                await _unitOfWork.CompleteAsync();
            }
            userId = guestUser.Id;
        }

        // 1. Validate question (Security, injection, off-topic keywords)
        var validation = await _validationService.ValidateQuestionAsync(request.Message);
        if (!validation.IsValid)
        {
            return new ChatResponseDto 
            { 
                Success = false, 
                Message = validation.Message, 
                Response = validation.Message,
                ConversationId = request.ConversationId ?? 0
            };
        }

        // 2. Search database (Products & FAQs)
        var matchedContext = await SearchKnowledgeBase(request.Message);

        // BEFORE AI service execution: if context is empty, do NOT proceed to AI
        if (string.IsNullOrWhiteSpace(matchedContext) || matchedContext.Trim() == "Relevant Sales Information:")
        {
            return new ChatResponseDto 
            { 
                Success = false, 
                Message = "Information not found in sales database.", 
                Response = "Information not found in sales database.",
                ConversationId = request.ConversationId ?? 0
            };
        }

        // 3. Get or create conversation (Guest or user)
        ChatConversation? conversation = null;
        if (request.ConversationId.HasValue && request.ConversationId.Value > 0)
        {
            conversation = await _unitOfWork.Repository<ChatConversation>().GetByIdAsync(request.ConversationId.Value);
        }
        
        if (conversation == null)
        {
            conversation = new ChatConversation { UserId = userId };
            await _unitOfWork.Repository<ChatConversation>().AddAsync(conversation);
            await _unitOfWork.CompleteAsync();
        }

        // 4. Save user message to database
        var userMsg = new ChatMessage { ConversationId = conversation.Id, SenderType = "User", Message = request.Message };
        await _unitOfWork.Repository<ChatMessage>().AddAsync(userMsg);

        // 5. Generate AI response (Delegated to Groq API)
        var aiResponse = await _aiService.GenerateResponseAsync(request.Message, matchedContext);

        // 6. Final AI Response Validation (Post-AI check)
        aiResponse = ValidateAndFilterAiResponse(aiResponse, matchedContext);

        // 7. Save bot message to database
        var botMsg = new ChatMessage { ConversationId = conversation.Id, SenderType = "Bot", Message = aiResponse };
        await _unitOfWork.Repository<ChatMessage>().AddAsync(botMsg);

        await _unitOfWork.CompleteAsync();

        return new ChatResponseDto
        {
            Success = true,
            Response = aiResponse,
            ConversationId = conversation.Id
        };
    }

    private string ValidateAndFilterAiResponse(string aiResponse, string context)
    {
        if (string.IsNullOrWhiteSpace(aiResponse))
        {
            return "Information not found in sales database.";
        }

        // Check for common fallback/error phrases
        if (aiResponse.Contains("System connection error", StringComparison.OrdinalIgnoreCase))
        {
            return "System connection error. Please try again later.";
        }

        // If AI returned a rejection phrase
        if (aiResponse.Contains("I can only help with company sales related information", StringComparison.OrdinalIgnoreCase))
        {
            return "I can only help with company sales related information.";
        }

        if (aiResponse.Contains("Information not found in sales database", StringComparison.OrdinalIgnoreCase))
        {
            return "Information not found in sales database.";
        }

        // Detect if the AI hallucinated general public knowledge that is completely absent from context
        // Check if response mentions standard model descriptors
        string[] forbiddenWords = { "openai", "chatgpt", "large language model", "llm", "assistant", "ai model" };
        foreach (var word in forbiddenWords)
        {
            if (aiResponse.Contains(word, StringComparison.OrdinalIgnoreCase) && !context.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                return "I can only help with company sales related information.";
            }
        }

        return aiResponse;
    }

    private async Task<string> SearchKnowledgeBase(string question)
    {
        var faqs = await _unitOfWork.Repository<SalesFaq>().GetAllAsync();
        var products = await _unitOfWork.Repository<SalesProduct>().GetAllAsync();

        var matchedProducts = new List<SalesProduct>();
        foreach (var p in products)
        {
            // Direct product name match
            if (question.Contains(p.ProductName, StringComparison.OrdinalIgnoreCase))
            {
                matchedProducts.Add(p);
                continue;
            }

            // Match based on distinctive keywords of the product names
            string[] distinctiveKeywords = p.ProductName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var kw in distinctiveKeywords)
            {
                // Exclude generic small terms
                if (kw.Length > 2 && !string.Equals(kw, "System", StringComparison.OrdinalIgnoreCase))
                {
                    // Strict word-boundary match to prevent substring false-positives
                    string pattern = $@"\b{System.Text.RegularExpressions.Regex.Escape(kw)}\b";
                    if (System.Text.RegularExpressions.Regex.IsMatch(question, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        matchedProducts.Add(p);
                        break;
                    }
                }
            }
        }

        var matchedFaqs = new List<SalesFaq>();
        foreach (var f in faqs)
        {
            // Match if direct question matches
            if (question.Contains(f.Question.Replace("?", ""), StringComparison.OrdinalIgnoreCase))
            {
                matchedFaqs.Add(f);
                continue;
            }

            // Match if distinct keywords from FAQ keywords match the question as whole words
            if (!string.IsNullOrEmpty(f.Keywords))
            {
                var faqKeywords = f.Keywords.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var kw in faqKeywords)
                {
                    string pattern = $@"\b{System.Text.RegularExpressions.Regex.Escape(kw)}\b";
                    if (System.Text.RegularExpressions.Regex.IsMatch(question, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        matchedFaqs.Add(f);
                        break;
                    }
                }
            }
        }

        var context = "Relevant Sales Information:\n";
        foreach (var faq in matchedFaqs)
        {
            context += $"Q: {faq.Question}\nA: {faq.Answer}\n";
        }
        foreach (var product in matchedProducts.DistinctBy(p => p.Id))
        {
            context += $"Product: {product.ProductName}\nDescription: {product.ProductDescription}\nFeatures: {product.Features}\nPricing: {product.Pricing}\n";
        }

        return context;
    }
}

using SalesChatbot.Application.DTOs;

namespace SalesChatbot.Application.Interfaces;

public interface IChatbotService
{
    Task<ChatResponseDto> AskQuestionAsync(ChatRequestDto request, int userId);
}

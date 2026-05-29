namespace SalesChatbot.Application.DTOs;

public class ChatRequestDto
{
    public string Message { get; set; } = string.Empty;
    public int? ConversationId { get; set; }
}

public class ChatResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public int ConversationId { get; set; }
}

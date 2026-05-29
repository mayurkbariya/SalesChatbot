using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public int ConversationId { get; set; }
    public ChatConversation Conversation { get; set; } = null!;
    public string SenderType { get; set; } = string.Empty; // User or Bot
    public string Message { get; set; } = string.Empty;
}

using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class ChatConversation : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

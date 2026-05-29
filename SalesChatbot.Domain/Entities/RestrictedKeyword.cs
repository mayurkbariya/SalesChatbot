using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class RestrictedKeyword : BaseEntity
{
    public string Keyword { get; set; } = string.Empty;
}

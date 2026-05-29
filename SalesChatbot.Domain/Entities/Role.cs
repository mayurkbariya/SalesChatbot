using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}

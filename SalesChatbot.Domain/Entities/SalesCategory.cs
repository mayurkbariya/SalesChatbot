using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class SalesCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<SalesProduct> Products { get; set; } = new List<SalesProduct>();
}

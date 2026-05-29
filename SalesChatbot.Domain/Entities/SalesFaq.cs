using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class SalesFaq : BaseEntity
{
    public int ProductId { get; set; }
    public SalesProduct Product { get; set; } = null!;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
}

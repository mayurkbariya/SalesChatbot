using SalesChatbot.Domain.Common;

namespace SalesChatbot.Domain.Entities;

public class SalesProduct : BaseEntity
{
    public int CategoryId { get; set; }
    public SalesCategory Category { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Features { get; set; } = string.Empty;
    public string Pricing { get; set; } = string.Empty;
    public string TargetAudience { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public ICollection<SalesFaq> Faqs { get; set; } = new List<SalesFaq>();
}

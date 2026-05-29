namespace SalesChatbot.Application.DTOs;

public class SalesCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class SalesProductDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Features { get; set; } = string.Empty;
    public string Pricing { get; set; } = string.Empty;
    public string TargetAudience { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class SalesFaqDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
}

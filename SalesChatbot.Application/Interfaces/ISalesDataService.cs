using SalesChatbot.Application.DTOs;

namespace SalesChatbot.Application.Interfaces;

public interface ISalesDataService
{
    Task<IEnumerable<SalesCategoryDto>> GetCategoriesAsync();
    Task<IEnumerable<SalesProductDto>> GetProductsAsync();
    Task<IEnumerable<SalesFaqDto>> GetFaqsAsync();
}

using SalesChatbot.Application.DTOs;
using SalesChatbot.Application.Interfaces;
using SalesChatbot.Domain.Entities;
using SalesChatbot.Domain.Interfaces;

namespace SalesChatbot.Application.Services;

public class SalesDataService : ISalesDataService
{
    private readonly IUnitOfWork _unitOfWork;

    public SalesDataService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SalesCategoryDto>> GetCategoriesAsync()
    {
        var categories = await _unitOfWork.Repository<SalesCategory>().GetAllAsync();
        return categories.Select(c => new SalesCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        });
    }

    public async Task<IEnumerable<SalesProductDto>> GetProductsAsync()
    {
        var products = await _unitOfWork.Repository<SalesProduct>().GetAllAsync();
        return products.Select(p => new SalesProductDto
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            ProductName = p.ProductName,
            ProductDescription = p.ProductDescription,
            Features = p.Features,
            Pricing = p.Pricing,
            TargetAudience = p.TargetAudience,
            Benefits = p.Benefits,
            Status = p.Status
        });
    }

    public async Task<IEnumerable<SalesFaqDto>> GetFaqsAsync()
    {
        var faqs = await _unitOfWork.Repository<SalesFaq>().GetAllAsync();
        return faqs.Select(f => new SalesFaqDto
        {
            Id = f.Id,
            ProductId = f.ProductId,
            Question = f.Question,
            Answer = f.Answer,
            Keywords = f.Keywords
        });
    }
}

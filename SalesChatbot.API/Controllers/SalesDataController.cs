using Microsoft.AspNetCore.Mvc;
using SalesChatbot.Application.Interfaces;

namespace SalesChatbot.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SalesDataController : ControllerBase
{
    private readonly ISalesDataService _salesDataService;

    public SalesDataController(ISalesDataService salesDataService)
    {
        _salesDataService = salesDataService;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await _salesDataService.GetCategoriesAsync());

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts() => Ok(await _salesDataService.GetProductsAsync());

    [HttpGet("faqs")]
    public async Task<IActionResult> GetFaqs() => Ok(await _salesDataService.GetFaqsAsync());
}

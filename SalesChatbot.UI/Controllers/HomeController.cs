using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SalesChatbot.Application.Interfaces;

namespace SalesChatbot.UI.Controllers;

public class HomeController : Controller
{
    private readonly ISalesDataService _salesDataService;

    public HomeController(ISalesDataService salesDataService)
    {
        _salesDataService = salesDataService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _salesDataService.GetProductsAsync();
        return View(products);
    }
}

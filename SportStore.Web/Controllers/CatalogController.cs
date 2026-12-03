using Microsoft.AspNetCore.Mvc;
using SportStore.Core.Data;
using SportStore.Core.Services;

namespace SportStore.Web.Controllers;

public class CatalogController : Controller
{
    private readonly IProductCatalogService catalog;
    public CatalogController(IProductCatalogService catalog) { this.catalog = catalog; }

    public Task<IActionResult> Index(string? search) => CatalogPageAsync(search, null);
    public Task<IActionResult> Shoes(string? search) => CatalogPageAsync(search, CatalogCategories.Shoes);
    public Task<IActionResult> Clothing(string? search) => CatalogPageAsync(search, CatalogCategories.Clothing);
    public Task<IActionResult> Equipment(string? search) => CatalogPageAsync(search, CatalogCategories.Equipment);

    public async Task<IActionResult> Details(int id)
    {
        var product = await catalog.GetDetailsAsync(id);
        return product == null ? NotFound() : View(product);
    }

    private async Task<IActionResult> CatalogPageAsync(string? search, string? category)
        => View("Index", await catalog.GetCatalogAsync(search, category));
}

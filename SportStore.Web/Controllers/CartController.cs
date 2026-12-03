using Microsoft.AspNetCore.Mvc;
using SportStore.Core.Services;
using SportStore.Web.Models;
using SportStore.Web.Services;

namespace SportStore.Web.Controllers;

public class CartController(IProductCatalogService catalog, CartStore cart) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index()
    {
        var items = cart.GetItems();
        var products = (await catalog.GetVariantsAsync(items.Keys)).ToDictionary(variant => variant.Id);
        var lines = items.Select(item =>
            new CartLine(item.Key, item.Value, products.GetValueOrDefault(item.Key))).ToArray();
        return View(lines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int variantId, int quantity)
    {
        var product = await catalog.GetDetailsAsync(productId);
        if (product is null) return NotFound();

        var variant = product.Variants.SingleOrDefault(item => item.Id == variantId);
        if (!ModelState.IsValid || variant is null || !cart.TryAdd(variantId, quantity, variant.Stock))
        {
            TempData["CartError"] = "Избери наличен вариант и количество, което се побира в наличността.";
            return RedirectToAction(nameof(CatalogController.Details), "Catalog", new { id = productId });
        }

        TempData["CartMessage"] = "Артикулът е добавен в количката.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int variantId, int quantity)
    {
        var variants = await catalog.GetVariantsAsync([variantId]);
        var variant = variants.SingleOrDefault();
        if (!ModelState.IsValid || variant is null || !cart.TryUpdate(variantId, quantity, variant.Stock))
        {
            TempData["CartError"] = "Количеството не може да бъде променено. Провери наличността.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int variantId)
    {
        cart.Remove(variantId);
        return RedirectToAction(nameof(Index));
    }
}

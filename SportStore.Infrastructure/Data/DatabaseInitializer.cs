using System.Data;
using Microsoft.EntityFrameworkCore;
using SportStore.Core.Data;

namespace SportStore.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var productNames = (await db.Products.Select(product => product.Name).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var newProducts = CatalogSeedData.CreateProducts(includeOriginalProducts: productNames.Count == 0)
            .Where(product => !productNames.Contains(product.Name))
            .ToArray();

        var categories = await db.Categories.ToDictionaryAsync(category => category.Name, StringComparer.OrdinalIgnoreCase);
        var brands = await db.Brands.ToDictionaryAsync(brand => brand.Name, StringComparer.OrdinalIgnoreCase);
        var sports = await db.Sports.ToDictionaryAsync(sport => sport.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var product in newProducts)
        {
            product.Category = categories.GetValueOrDefault(product.Category.Name, product.Category);
            product.Brand = brands.GetValueOrDefault(product.Brand.Name, product.Brand);
            product.Sport = sports.GetValueOrDefault(product.Sport.Name, product.Sport);
        }

        db.Products.AddRange(newProducts);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}

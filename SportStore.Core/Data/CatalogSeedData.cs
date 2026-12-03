using SportStore.Core.Models;

namespace SportStore.Core.Data;

public static class CatalogSeedData
{
    public static IReadOnlyList<Product> CreateProducts(bool includeOriginalProducts = true)
    {
        var shoes = new Category { Name = CatalogCategories.Shoes };
        var clothes = new Category { Name = CatalogCategories.Clothing };
        var equipment = new Category { Name = CatalogCategories.Equipment };
        var aerofit = new Brand { Name = "AeroFit" };
        var peak = new Brand { Name = "Peak" };
        var core = new Brand { Name = "CoreSport" };
        var running = new Sport { Name = "Бягане" };
        var football = new Sport { Name = "Футбол" };
        var fitness = new Sport { Name = "Фитнес" };

        var products = new List<Product>();
        if (includeOriginalProducts)
        {
            products.AddRange([
                CreateProduct("Обувки Aero Run", "Леки обувки за ежедневно бягане с дишаща горна част.",
                    79.90m, "shoes.svg", shoes, aerofit, running, ("42", "Син", 8), ("43", "Син", 5)),
                CreateProduct("Тениска Active Dry", "Спортна тениска с бързосъхнеща материя за тренировки.",
                    24.90m, "shirt.svg", clothes, aerofit, fitness, ("M", "Оранжев", 12), ("L", "Оранжев", 9)),
                CreateProduct("Футболна топка Match Pro", "Устойчива топка за тренировки и свободна игра.",
                    32.00m, "ball.svg", equipment, peak, football, ("5", "Бял", 15), ("4", "Бял", 7)),
                CreateProduct("Постелка Balance", "Неплъзгаща се постелка за упражнения у дома.",
                    29.90m, "mat.svg", equipment, core, fitness, ("6 мм", "Зелен", 0), ("6 мм", "Син", 0)),
                CreateProduct("Раница Daily Sport", "Спортна раница с отделение за екип и принадлежности.",
                    35.00m, "backpack.svg", equipment, core, fitness, ("20 л", "Черен", 6), ("20 л", "Оранжев", 4)),
                CreateProduct("Дъмбел Core 5", "Дъмбел с удобно покритие за домашни силови тренировки.",
                    19.90m, "dumbbell.svg", equipment, peak, fitness, ("5 кг", "Черен", 14), ("3 кг", "Черен", 11))
            ]);
        }

        products.AddRange([
            CreateProduct("Обувки Ridge Trail", "Обувки за бягане по пътеки с грайферна подметка и подсилен връх.",
                94.90m, "ridge-trail.png", shoes, peak, running,
                ("40", "Тъмнозелен", 4), ("41", "Тъмнозелен", 6), ("42", "Тъмнозелен", 8), ("43", "Тъмнозелен", 3)),
            CreateProduct("Обувки Tempo Flex", "Ниски тренировъчни обувки с гъвкава гумена подметка.",
                64.90m, "tempo-flex.png", shoes, core, fitness,
                ("39", "Антрацит", 4), ("40", "Антрацит", 5), ("41", "Антрацит", 7), ("42", "Антрацит", 0)),
            CreateProduct("Суитшърт Transit", "Мек суитшърт с качулка и голям преден джоб за загрявка и свободно време.",
                49.90m, "transit-hoodie.png", clothes, aerofit, fitness,
                ("S", "Пясъчен", 3), ("M", "Пясъчен", 7), ("L", "Пясъчен", 6), ("XL", "Пясъчен", 2)),
            CreateProduct("Шорти Court Motion", "Леки тренировъчни шорти с ластична талия и оранжев кант.",
                29.90m, "court-motion.png", clothes, peak, football,
                ("S", "Тъмносин", 5), ("M", "Тъмносин", 9), ("L", "Тъмносин", 5), ("XL", "Тъмносин", 4))
        ]);
        return products;
    }

    private static Product CreateProduct(string name, string description, decimal price, string imageFile,
        Category category, Brand brand, Sport sport,
        params (string Size, string Color, int Stock)[] variants)
    {
        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            ImagePath = $"/images/{imageFile}",
            Category = category,
            Brand = brand,
            Sport = sport,
            Variants = variants.Select(x => new ProductVariant
            {
                Size = x.Size,
                Color = x.Color,
                Stock = x.Stock
            }).ToList()
        };
    }
}

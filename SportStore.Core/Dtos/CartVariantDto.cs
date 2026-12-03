namespace SportStore.Core.Dtos;

public sealed record CartVariantDto(
    int Id, int ProductId, string Name, string ImagePath, decimal Price,
    string Size, string Color, int Stock);

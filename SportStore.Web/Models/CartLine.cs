using SportStore.Core.Dtos;

namespace SportStore.Web.Models;

public sealed record CartLine(int VariantId, int Quantity, CartVariantDto? Product)
{
    public decimal Subtotal => (Product?.Price ?? 0m) * Quantity;
}

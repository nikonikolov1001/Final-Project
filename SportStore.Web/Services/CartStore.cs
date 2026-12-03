using Microsoft.Extensions.Caching.Memory;

namespace SportStore.Web.Services;

public sealed class CartStore(IMemoryCache cache, IHttpContextAccessor httpContext)
{
    private const string CookieName = ".SportStore.Cart";
    private static readonly TimeSpan CartLifetime = TimeSpan.FromDays(1);
    private static readonly object RequestCartId = new();
    private readonly object creationLock = new();

    public Dictionary<int, int> GetItems()
    {
        var items = FindCart();
        if (items is null) return [];

        lock (items)
        {
            return new Dictionary<int, int>(items);
        }
    }

    public bool TryAdd(int variantId, int quantity, int stock)
    {
        if (quantity < 1 || quantity > stock) return false;

        var items = GetOrCreateCart();
        lock (items)
        {
            var currentQuantity = items.GetValueOrDefault(variantId);
            if (quantity > stock - currentQuantity) return false;

            items[variantId] = currentQuantity + quantity;
            return true;
        }
    }

    public bool TryUpdate(int variantId, int quantity, int stock)
    {
        var items = FindCart();
        if (items is null || quantity < 1 || quantity > stock) return false;

        lock (items)
        {
            if (!items.ContainsKey(variantId)) return false;

            items[variantId] = quantity;
            return true;
        }
    }

    public void Remove(int variantId)
    {
        var items = FindCart();
        if (items is null) return;

        lock (items)
        {
            items.Remove(variantId);
        }
    }

    private Dictionary<int, int>? FindCart() => cache.Get<Dictionary<int, int>>(GetCartId());

    private Dictionary<int, int> GetOrCreateCart()
    {
        var id = GetCartId();
        lock (creationLock)
        {
            return cache.Get<Dictionary<int, int>>(id)
                ?? cache.Set(id, new Dictionary<int, int>(), CartLifetime);
        }
    }

    private Guid GetCartId()
    {
        var context = httpContext.HttpContext!;
        if (context.Items.TryGetValue(RequestCartId, out var savedId) && savedId is Guid cartId)
            return cartId;

        if (!Guid.TryParseExact(context.Request.Cookies[CookieName], "N", out var id))
        {
            id = Guid.NewGuid();
            context.Response.Cookies.Append(CookieName, id.ToString("N"), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps,
                MaxAge = CartLifetime
            });
        }

        context.Items[RequestCartId] = id;
        return id;
    }
}

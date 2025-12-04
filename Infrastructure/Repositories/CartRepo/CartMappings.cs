using Domain.Entities.CartEntity;
using Infrastructure.Documents.Cart;

namespace Infrastructure.Repositories.CartRepo;

internal static class CartMappings
{
    // --- SINGLE ITEM MAPPINGS (New, Granular) ---

    public static CartItemDocument ToDocument(this CartItem item)
    {
        return new CartItemDocument
        {
            Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id, // Ensure ID exists
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            UnitPrice = item.UnitPrice,
            Quantity = item.Quantity
        };
    }

    public static CartItem ToDomain(this CartItemDocument doc)
    {
        return new CartItem
        {
            Id = doc.Id,
            ProductId = doc.ProductId,
            ProductName = doc.ProductName,
            UnitPrice = doc.UnitPrice,
            Quantity = doc.Quantity
        };
    }

    // --- FULL CART MAPPINGS ---

    public static CartDocument ToDocument(this Cart cart)
    {
        return new CartDocument
        {
            Id = cart.Id,
            UserId = cart.UserId,
            CreatedAt = cart.CreatedAt,
            CreatedBy = cart.CreatedBy,
            LastUpdatedAt = cart.LastUpdatedAt,
            LastUpdatedBy = cart.LastUpdatedBy,
            // Uses the method above!
            Items = cart.Items.Select(i => i.ToDocument()).ToList() 
        };
    }

    public static Cart ToDomain(this CartDocument doc)
    {
        return new Cart
        {
            Id = doc.Id,
            UserId = doc.UserId,
            CreatedAt = doc.CreatedAt,
            CreatedBy = doc.CreatedBy,
            LastUpdatedAt = doc.LastUpdatedAt,
            LastUpdatedBy = doc.LastUpdatedBy,
            // Uses the method above!
            Items = doc.Items.Select(i => i.ToDomain()).ToList() 
        };
    }
}
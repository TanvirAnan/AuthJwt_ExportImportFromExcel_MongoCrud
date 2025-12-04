using Domain.Entities.CartEntity;

namespace Domain.Interfaces.ICart;

public interface ICartRepository
{
 Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
 Task AddItemAsync(Guid userId, CartItem item, CancellationToken cancellationToken = default);
 Task RemoveItemAsync(Guid userId, Guid cartItemId, CancellationToken cancellationToken = default);
 Task RemoveAllAsync(Guid userId, CancellationToken cancellationToken = default);
 Task UpsertAsync(Cart cart, CancellationToken cancellationToken = default);
}

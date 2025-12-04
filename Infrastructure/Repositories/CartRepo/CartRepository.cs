using Domain.Entities.CartEntity;
using Domain.Interfaces.ICart;
using Infrastructure.Documents.Cart;
using Infrastructure.Persistence.Mongo;
using Infrastructure.Repositories.CartRepo;
using MongoDB.Driver;

namespace Infrastructure.Repositories.CartRepo;

public class CartRepository : ICartRepository
{
    private readonly IMongoCollection<CartDocument> _carts;

    public CartRepository(IMongoDbContext context)
    {
        _carts = context.Carts;
    }


    public async Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<CartDocument>.Filter.Eq(c => c.UserId, userId);
        var doc = await _carts.Find(filter).FirstOrDefaultAsync(cancellationToken);
        return doc?.ToDomain();
    }

    public async Task AddItemAsync(Guid userId, CartItem item, CancellationToken ct = default)
    {
        var filter = Builders<CartDocument>.Filter.Eq(c => c.UserId, userId);

        var quantityUpdate = Builders<CartDocument>.Update
            .Inc("Items.$.Quantity", item.Quantity) 
            .Set("Items.$.UnitPrice", item.UnitPrice) 
            .Set(c => c.LastUpdatedAt, DateTimeOffset.UtcNow);

        var arrayFilter = Builders<CartDocument>.Filter.Where(
            c => c.Items.Any(i => i.ProductId == item.ProductId));

        var result = await _carts.UpdateOneAsync(
            filter & arrayFilter, 
            quantityUpdate,
            cancellationToken: ct);


        if (result.ModifiedCount == 0)
        {
            var itemDoc = item.ToDocument();

            var pushUpdate = Builders<CartDocument>.Update
                .Push(c => c.Items, itemDoc)
                .Set(c => c.LastUpdatedAt, DateTimeOffset.UtcNow)
                .SetOnInsert(c => c.Id, Guid.NewGuid())
                .SetOnInsert(c => c.UserId, userId)
                ;

            var options = new FindOneAndUpdateOptions<CartDocument> { IsUpsert = true };

            await _carts.FindOneAndUpdateAsync(filter, pushUpdate, options, ct);
        }
    }

 
    public async Task RemoveItemAsync(Guid userId, Guid cartItemId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<CartDocument>.Filter.Eq(c => c.UserId, userId);

        var update = Builders<CartDocument>.Update

            .PullFilter(c => c.Items, i => i.Id == cartItemId)
            .Set(c => c.LastUpdatedAt, DateTimeOffset.UtcNow)
            .Set(c => c.LastUpdatedBy, userId);

        await _carts.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
    }

    public async Task RemoveAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<CartDocument>.Filter.Eq(c => c.UserId, userId);

        await _carts.DeleteOneAsync(filter, cancellationToken);
    }


    public async Task UpsertAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        
        var doc = cart.ToDocument();


        var filter = Builders<CartDocument>.Filter.Eq(c => c.UserId, cart.UserId);

 
        var options = new ReplaceOptions { IsUpsert = true };

      
        await _carts.ReplaceOneAsync(filter, doc, options, cancellationToken);
    }
}
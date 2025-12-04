using Infrastructure.Documents.Cart;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Infrastructure.Persistence.Mongo;

public interface IMongoDbContext
{
    IMongoCollection<CartDocument> Carts { get; }
}

public sealed class MongoDbContext : IMongoDbContext
{
    private readonly IMongoDatabase _db;
    public MongoDbContext(IOptions<MongoOptions> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        _db = client.GetDatabase(options.Value.Database);
        Carts = _db.GetCollection<CartDocument>(options.Value.CartsCollection);
    }
    public IMongoCollection<CartDocument> Carts { get; }
}

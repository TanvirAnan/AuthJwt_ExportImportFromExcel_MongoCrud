using Domain.Entities.ProductEntity;

namespace Domain.Interfaces.IProduct;

public interface IProductRepository
{
    Task<Product?> GetAsync(Guid id);
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);
    Task BulkInsertAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);
    // Measure EF Core AddRange+SaveChanges inside a transaction and rollback; returns elapsed milliseconds
    Task<long> BulkInsertUsingEfCoreAndRollbackAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

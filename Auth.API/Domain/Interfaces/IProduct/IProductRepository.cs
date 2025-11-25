using Domain.Entities.ProductEntity;

namespace Domain.Interfaces.IProduct;

public interface IProductRepository
{
 Task<Product?> GetAsync(Guid id);
 IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

 // Real insertion used by the application (fast, EFCore.BulkExtensions)
 Task BulkInsertAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);

 // Timing helpers (perform insert inside a transaction and rollback) to compare approaches
 Task<long> BulkInsertUsingEfCoreAndRollbackAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);
 Task<long> BulkInsertUsingBulkExtensionsAndRollbackAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);

 Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);
 Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);
 Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

using Domain.Entities.ProductEntity;
using Domain.Interfaces.IProduct;
using Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProdcutRepo;

public class ProductRepository : IProductRepository
{
 private readonly ApplicationDbContext _dbContext;
 public ProductRepository(ApplicationDbContext dbContext) => _dbContext = dbContext;

 public async Task<Product?> GetAsync(Guid id) => await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

 public async IAsyncEnumerable<Product> GetAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
 {
 await foreach (var p in _dbContext.Products.AsNoTracking().AsAsyncEnumerable().WithCancellation(cancellationToken)) yield return p;
 }

 public async Task BulkInsertAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default)
 {
 await _dbContext.Products.AddRangeAsync(products, cancellationToken);
 await _dbContext.SaveChangesAsync(cancellationToken);
 }

 public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
 {
 var entry = await _dbContext.Products.AddAsync(product, cancellationToken);
 return entry.Entity;
 }

 public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default)
 {
 _dbContext.Products.Update(product);
 await _dbContext.SaveChangesAsync(cancellationToken);
 return product;
 }

 public async Task SaveChangesAsync(CancellationToken cancellationToken = default) => await _dbContext.SaveChangesAsync(cancellationToken);
}

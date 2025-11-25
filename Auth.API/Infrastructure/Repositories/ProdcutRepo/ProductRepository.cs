using Domain.Entities.ProductEntity;
using Domain.Interfaces.IProduct;
using Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using EFCore.BulkExtensions;
using System.Diagnostics;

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
        var list = products.ToList();
        if (list.Count == 0) return;
        var bulkConfig = new BulkConfig
        {
            PreserveInsertOrder = true,
            SetOutputIdentity = false,
            BatchSize = 500,
        };
        await using var tx = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _dbContext.BulkInsertAsync(list, bulkConfig, cancellationToken: cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }
        catch
        {
            try { await tx.RollbackAsync(cancellationToken); } catch { }
            throw;
        }
    }

    // Measure plain EF Core AddRange+SaveChanges inside a transaction and rollback and return elapsed ms
    public async Task<long> BulkInsertUsingEfCoreAndRollbackAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default)
    {
        var list = products.ToList();
        if (list.Count == 0) return 0;
        var sw = Stopwatch.StartNew();
        // Use explicit transaction and rollback to avoid persisting test data
        await using var tx = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _dbContext.Products.AddRangeAsync(list, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await tx.RollbackAsync(cancellationToken);
        }
        catch
        {
            try { await tx.RollbackAsync(cancellationToken); } catch { }
        }
        sw.Stop();
        // Detach all entities to prevent state conflicts with subsequent BulkInsert
        _dbContext.ChangeTracker.Clear();
        return sw.ElapsedMilliseconds;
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

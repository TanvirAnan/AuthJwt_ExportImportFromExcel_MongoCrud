using Domain.Entities.ProductEntity;
using Domain.Entities.UserEntity;
using Domain.ValueObjects.UserValueObject;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Cryptography;

namespace Infrastructure.DbContexts;
//Comments
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        var seedId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var seedTime = new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        // Deterministic password hash for seed user (PBKDF2 SHA256, iterations=100000, fixed salt for migration stability)
        const int iterations = 100_000;
        byte[] salt = Convert.FromHexString("00112233445566778899AABBCCDDEEFF"); //16 bytes
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2("123456", salt, iterations, HashAlgorithmName.SHA256, 32);
        string storedPassword = $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = seedId,
                FirstName = "Sara",
                LastName = "Rasoulian",
                UserName = "sara",
                Email = new Email("sara@gmail.com"),
                Password = storedPassword,
                CreatedAt = seedTime,
                CreatedBy = Guid.Empty,
                LastUpdatedAt = seedTime,
                LastUpdatedBy = Guid.Empty
            });
    }
}
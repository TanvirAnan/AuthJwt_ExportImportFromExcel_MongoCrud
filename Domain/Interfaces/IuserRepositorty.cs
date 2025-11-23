using Domain.Entites;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetAsync(Guid userId);
    Task<User?> GetAsync(string userName, string password);
    Task<bool> ExistsByUserNameAsync(string userName);
    Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
    User Update(User user);
    Task SetCacheAsync(User user);
    Task SaveChangesAsync();
}

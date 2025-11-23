using Domain.Entites;
using Domain.Interfaces;
using Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Infrastructure.Repositories;
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IDistributedCache _distributedCache;
    private const string UserCachePrefix = "user-"; // prefix used for both id and username keys

    public UserRepository(ApplicationDbContext dbContext, IDistributedCache distributedCache)
    {
        _dbContext = dbContext;
        _distributedCache = distributedCache;
    }

    public async Task<User?> GetAsync(Guid userId)
    {
        var cacheKey = UserCachePrefix + userId.ToString();
        var cached = await _distributedCache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(cached))
        {
            return JsonConvert.DeserializeObject<User>(cached);
        }
        var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(c => c.Id == userId);
        if (user is not null)
        {
            await SetCacheAsync(user);
        }
        return user;
    }

    public async Task<User?> GetAsync(string userName, string password)
    {
        var cacheKey = UserCachePrefix + userName.ToLower();
        var cached = await _distributedCache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(cached))
        {
            var user = JsonConvert.DeserializeObject<User>(cached);
            if (user is not null && user.Password == password)
            {
                return user;
            }
        }
        var dbUser = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(c => c.UserName.ToLower() == userName.ToLower() && c.Password == password);
        if (dbUser is not null)
        {
            await SetCacheAsync(dbUser);
        }
        return dbUser;
    }

    public async Task<bool> ExistsByUserNameAsync(string userName)
    {
        return await _dbContext.Users.AnyAsync(u => u.UserName.ToLower() == userName.ToLower());
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        var entry = await _dbContext.Users.AddAsync(user, cancellationToken);
        return entry.Entity;
    }

    public User Update(User user)
    {
        var result = _dbContext.Users.Update(user);
        return result.Entity;
    }

    public async Task SetCacheAsync(User user)
    {
        var cacheKeyId = UserCachePrefix + user.Id.ToString();
        var cacheKeyUsername = UserCachePrefix + user.UserName.ToLower();
        var serialized = JsonConvert.SerializeObject(user);
        var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) };
        await _distributedCache.SetStringAsync(cacheKeyId, serialized, options);
        await _distributedCache.SetStringAsync(cacheKeyUsername, serialized, options);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
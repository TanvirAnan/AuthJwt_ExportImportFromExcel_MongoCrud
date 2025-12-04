using Domain.Interfaces.ICart;
using Infrastructure.Persistence.Mongo;
using Infrastructure.Repositories.CartRepo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class MongoServiceCollectionExtensions
{
    public static IServiceCollection AddMongoInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(MongoOptions.SectionName);
        services.Configure<MongoOptions>(section);
        services.AddSingleton<IMongoDbContext, MongoDbContext>();
        services.AddScoped<ICartRepository, CartRepository>();
        return services;
    }
}

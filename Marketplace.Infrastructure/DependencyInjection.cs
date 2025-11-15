using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                             ?? "Server=(localdb)\\mssqllocaldb;Database=MarketplaceDb;Trusted_Connection=True;";

        services.AddDbContext<MarketplaceDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}

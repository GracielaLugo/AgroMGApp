using AgroMG.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AgroMG.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAgroPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AgroDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}

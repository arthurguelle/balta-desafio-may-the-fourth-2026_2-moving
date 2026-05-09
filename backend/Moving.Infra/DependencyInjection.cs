using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moving.Application.Abstractions;
using Moving.Infra.Repositories;

namespace Moving.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? configuration["CONNECTIONSTRINGS__DEFAULT"]
            ?? throw new InvalidOperationException("Connection string 'Default' nao configurada.");

        services.AddScoped<IInventoryRepository>(_ => new PostgresInventoryRepository(connectionString));
        return services;
    }
}

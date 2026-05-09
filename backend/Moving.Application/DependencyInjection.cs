using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moving.Application.Abstractions;
using Moving.Application.Contracts;
using Moving.Application.Services;

namespace Moving.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RagOptions>(configuration.GetSection("Rag"));
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
}

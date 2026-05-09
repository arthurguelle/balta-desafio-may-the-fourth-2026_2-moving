using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moving.Ai.LmStudio;
using Moving.Application.Abstractions;

namespace Moving.Ai;

public static class DependencyInjection
{
    public static IServiceCollection AddAi(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<LmStudioOptions>(configuration.GetSection("LmStudio"));
        services.AddHttpClient<IEmbeddingService, LmStudioEmbeddingService>();
        return services;
    }
}

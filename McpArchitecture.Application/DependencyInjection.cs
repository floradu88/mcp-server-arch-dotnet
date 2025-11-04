using McpArchitecture.Application.Services;
using McpArchitecture.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace McpArchitecture.Application;

/// <summary>
/// Extension methods for dependency injection
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAgenticAiService, AgenticAiService>();
        
        return services;
    }
}


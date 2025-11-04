using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace McpArchitecture.Infrastructure;

/// <summary>
/// Extension methods for dependency injection
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register MCP Client
        services.AddHttpClient<IMcpClient, McpClient>(client =>
        {
            var baseUrl = configuration["McpSettings:BaseUrl"] ?? "https://api.example.com";
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Register Resource Provider
        services.AddSingleton<IMcpResourceProvider, McpResourceProvider>();

        // Register FileServer MCP Service
        services.AddScoped<IFileServerMcpService, FileServerMcpService>();

        return services;
    }
}


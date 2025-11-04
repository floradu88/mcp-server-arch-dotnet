using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.Extensions.Logging;

namespace McpArchitecture.Infrastructure.Services;

/// <summary>
/// In-memory implementation of resource provider
/// </summary>
public class McpResourceProvider : IMcpResourceProvider
{
    private readonly Dictionary<string, McpResource> _resources;
    private readonly ILogger<McpResourceProvider> _logger;

    public McpResourceProvider(ILogger<McpResourceProvider> logger)
    {
        _resources = new Dictionary<string, McpResource>();
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Initialize with default resources
        InitializeDefaultResources();
    }

    public Task<McpResource?> GetResourceAsync(string resourceId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting resource: {ResourceId}", resourceId);

        _resources.TryGetValue(resourceId, out var resource);
        return Task.FromResult(resource);
    }

    public Task<IEnumerable<McpResource>> GetAllResourcesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all resources");
        return Task.FromResult<IEnumerable<McpResource>>(_resources.Values);
    }

    public Task<McpResource> RegisterResourceAsync(McpResource resource, CancellationToken cancellationToken = default)
    {
        if (resource == null)
        {
            throw new ArgumentNullException(nameof(resource));
        }

        _logger.LogInformation("Registering resource: {ResourceId}, Name: {Name}", resource.Id, resource.Name);

        _resources[resource.Id] = resource;
        return Task.FromResult(resource);
    }

    private void InitializeDefaultResources()
    {
        var defaultResources = new[]
        {
            new McpResource
            {
                Id = "resource-1",
                Name = "Default Context Resource",
                Type = "context",
                Uri = "internal://context/default",
                Description = "Default context resource for MCP operations"
            },
            new McpResource
            {
                Id = "resource-2",
                Name = "Configuration Resource",
                Type = "configuration",
                Uri = "internal://config/default",
                Description = "Configuration resource for MCP settings"
            }
        };

        foreach (var resource in defaultResources)
        {
            _resources[resource.Id] = resource;
        }

        _logger.LogInformation("Initialized {Count} default resources", defaultResources.Length);
    }
}


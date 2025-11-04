using McpArchitecture.Domain.Models;

namespace McpArchitecture.Domain.Interfaces;

/// <summary>
/// Interface for providing resources to the Agentic AI
/// </summary>
public interface IMcpResourceProvider
{
    Task<McpResource?> GetResourceAsync(string resourceId, CancellationToken cancellationToken = default);
    Task<IEnumerable<McpResource>> GetAllResourcesAsync(CancellationToken cancellationToken = default);
    Task<McpResource> RegisterResourceAsync(McpResource resource, CancellationToken cancellationToken = default);
}


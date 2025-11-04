using McpArchitecture.Domain.Models;

namespace McpArchitecture.Domain.Interfaces;

/// <summary>
/// Interface for MCP client communication
/// </summary>
public interface IMcpClient
{
    Task<McpResponse> SendRequestAsync(McpRequest request, CancellationToken cancellationToken = default);
    Task<McpMessage> SendMessageAsync(McpMessage message, CancellationToken cancellationToken = default);
    Task<IEnumerable<McpResource>> GetResourcesAsync(CancellationToken cancellationToken = default);
}


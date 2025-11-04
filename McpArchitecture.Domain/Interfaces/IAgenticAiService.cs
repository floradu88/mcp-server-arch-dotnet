using McpArchitecture.Domain.Models;

namespace McpArchitecture.Domain.Interfaces;

/// <summary>
/// Interface for the Agentic AI service that processes requests and communicates with LLM
/// </summary>
public interface IAgenticAiService
{
    Task<McpResponse> ProcessRequestAsync(McpRequest request, CancellationToken cancellationToken = default);
    Task<McpMessage> ProcessMessageAsync(McpMessage message, CancellationToken cancellationToken = default);
    Task InitializeAsync(CancellationToken cancellationToken = default);
}


using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.Extensions.Logging;

namespace McpArchitecture.Application.Services;

/// <summary>
/// Service for processing requests and managing communication with LLM
/// </summary>
public class AgenticAiService : IAgenticAiService
{
    private readonly IMcpClient _mcpClient;
    private readonly IMcpResourceProvider _resourceProvider;
    private readonly ILogger<AgenticAiService> _logger;

    public AgenticAiService(
        IMcpClient mcpClient,
        IMcpResourceProvider resourceProvider,
        ILogger<AgenticAiService> logger)
    {
        _mcpClient = mcpClient ?? throw new ArgumentNullException(nameof(mcpClient));
        _resourceProvider = resourceProvider ?? throw new ArgumentNullException(nameof(resourceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<McpResponse> ProcessRequestAsync(McpRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Processing MCP request: {RequestId}, Method: {Method}", request.Id, request.Method);

        try
        {
            // Get available resources
            var resources = await _resourceProvider.GetAllResourcesAsync(cancellationToken);

            // Enhance request with resource context
            if (request.Parameters == null)
            {
                request.Parameters = new Dictionary<string, object>();
            }

            request.Parameters["availableResources"] = resources.Select(r => r.Id).ToList();

            // Send request via MCP client
            var response = await _mcpClient.SendRequestAsync(request, cancellationToken);

            _logger.LogInformation("Request processed successfully: {RequestId}", request.Id);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing request: {RequestId}", request.Id);
            return new McpResponse
            {
                Id = request.Id,
                Success = false,
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    public async Task<McpMessage> ProcessMessageAsync(McpMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Processing MCP message: {MessageId}, Type: {Type}", message.Id, message.Type);

        try
        {
            // Process message and send via MCP client
            var response = await _mcpClient.SendMessageAsync(message, cancellationToken);

            _logger.LogInformation("Message processed successfully: {MessageId}", message.Id);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message: {MessageId}", message.Id);
            throw;
        }
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing Agentic AI Service");

        try
        {
            // Initialize resources
            var resources = await _resourceProvider.GetAllResourcesAsync(cancellationToken);
            _logger.LogInformation("Initialized with {Count} resources", resources.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during initialization");
            throw;
        }
    }
}


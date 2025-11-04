using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace McpArchitecture.Infrastructure.Services;

/// <summary>
/// Implementation of MCP client for communicating with LLM
/// </summary>
public class McpClient : IMcpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<McpClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public McpClient(
        HttpClient httpClient,
        ILogger<McpClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    public async Task<McpResponse> SendRequestAsync(McpRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending MCP request: {RequestId}, Method: {Method}", request.Id, request.Method);

        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/mcp/request", request, _jsonOptions, cancellationToken);
            response.EnsureSuccessStatusCode();

            var mcpResponse = await response.Content.ReadFromJsonAsync<McpResponse>(_jsonOptions, cancellationToken);

            if (mcpResponse == null)
            {
                throw new InvalidOperationException("Failed to deserialize MCP response");
            }

            _logger.LogInformation("MCP request completed: {RequestId}", request.Id);
            return mcpResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending MCP request: {RequestId}", request.Id);
            throw;
        }
    }

    public async Task<McpMessage> SendMessageAsync(McpMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending MCP message: {MessageId}, Type: {Type}", message.Id, message.Type);

        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/mcp/message", message, _jsonOptions, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseMessage = await response.Content.ReadFromJsonAsync<McpMessage>(_jsonOptions, cancellationToken);

            if (responseMessage == null)
            {
                throw new InvalidOperationException("Failed to deserialize MCP message response");
            }

            _logger.LogInformation("MCP message sent: {MessageId}", message.Id);
            return responseMessage;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending MCP message: {MessageId}", message.Id);
            throw;
        }
    }

    public async Task<IEnumerable<McpResource>> GetResourcesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting MCP resources");

        try
        {
            var response = await _httpClient.GetAsync("api/mcp/resources", cancellationToken);
            response.EnsureSuccessStatusCode();

            var resources = await response.Content.ReadFromJsonAsync<IEnumerable<McpResource>>(_jsonOptions, cancellationToken);

            _logger.LogInformation("Retrieved {Count} MCP resources", resources?.Count() ?? 0);
            return resources ?? Enumerable.Empty<McpResource>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting MCP resources");
            throw;
        }
    }
}


namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents a response in the Model Context Protocol
/// </summary>
public class McpResponse
{
    public string Id { get; set; } = string.Empty;
    public bool Success { get; set; }
    public object? Data { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}


namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents a request in the Model Context Protocol
/// </summary>
public class McpRequest
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Method { get; set; } = string.Empty;
    public Dictionary<string, object>? Parameters { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}


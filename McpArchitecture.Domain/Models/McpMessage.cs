namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents a message in the Model Context Protocol
/// </summary>
public class McpMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public Dictionary<string, object>? Metadata { get; set; }
    public string? Source { get; set; }
    public string? Destination { get; set; }
}


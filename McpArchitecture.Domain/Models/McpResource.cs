namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents a resource that can be used by the Agentic AI
/// </summary>
public class McpResource
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Uri { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Dictionary<string, object>? Properties { get; set; }
}


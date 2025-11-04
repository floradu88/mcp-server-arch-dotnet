namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents an MCP JSON-RPC 2.0 request format
/// </summary>
public class McpJsonRequest
{
    public string Jsonrpc { get; set; } = "2.0";
    public string? Id { get; set; }
    public string Method { get; set; } = string.Empty;
    public object? Params { get; set; }
}


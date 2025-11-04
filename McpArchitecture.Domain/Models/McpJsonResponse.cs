namespace McpArchitecture.Domain.Models;

/// <summary>
/// Represents an MCP JSON-RPC 2.0 response format
/// </summary>
public class McpJsonResponse
{
    public string Jsonrpc { get; set; } = "2.0";
    public string? Id { get; set; }
    public object? Result { get; set; }
    public McpJsonError? Error { get; set; }
}

/// <summary>
/// MCP JSON-RPC error object
/// </summary>
public class McpJsonError
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}


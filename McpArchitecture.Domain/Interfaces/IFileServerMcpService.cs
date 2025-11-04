using McpArchitecture.Domain.Models;

namespace McpArchitecture.Domain.Interfaces;

/// <summary>
/// Interface for FileServer MCP operations
/// </summary>
public interface IFileServerMcpService
{
    Task<McpJsonResponse> ListFilesAsync(string? directory = null, string? requestId = null, CancellationToken cancellationToken = default);
    Task<McpJsonResponse> ReadFileAsync(string path, string? requestId = null, CancellationToken cancellationToken = default);
    Task<McpJsonResponse> WriteFileAsync(string path, string content, string? requestId = null, CancellationToken cancellationToken = default);
    Task<McpJsonResponse> GetFileInfoAsync(string path, string? requestId = null, CancellationToken cancellationToken = default);
    Task<McpJsonResponse> CreateDirectoryAsync(string path, string? requestId = null, CancellationToken cancellationToken = default);
    Task<McpJsonResponse> DeleteFileAsync(string path, string? requestId = null, CancellationToken cancellationToken = default);
}


using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace McpArchitecture.Infrastructure.Services;

/// <summary>
/// Implementation of FileServer MCP service
/// </summary>
public class FileServerMcpService : IFileServerMcpService
{
    private readonly string _baseDirectory;
    private readonly ILogger<FileServerMcpService> _logger;

    public FileServerMcpService(
        IConfiguration configuration,
        ILogger<FileServerMcpService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        // Get base directory from configuration or use default
        var baseDir = configuration["FileServer:BaseDirectory"] ?? "files";
        
        // Normalize the base directory path
        _baseDirectory = Path.GetFullPath(baseDir);
        
        // Ensure base directory exists
        try
        {
            if (!Directory.Exists(_baseDirectory))
            {
                Directory.CreateDirectory(_baseDirectory);
                _logger.LogInformation("Created base directory: {BaseDirectory}", _baseDirectory);
            }
            else
            {
                _logger.LogInformation("Using base directory: {BaseDirectory}", _baseDirectory);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create base directory: {BaseDirectory}", _baseDirectory);
            throw;
        }
    }

    private string GetFullPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return Path.GetFullPath(_baseDirectory);
        }

        // Normalize path separators (handle both / and \)
        path = path.Replace('/', Path.DirectorySeparatorChar);
        
        // Remove leading directory separators to prevent escaping base directory
        path = path.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        
        // Validate path doesn't contain invalid characters
        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
        {
            throw new ArgumentException($"Path contains invalid characters: {path}");
        }

        // Security: Ensure path is within base directory
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, path));
            var baseFullPath = Path.GetFullPath(_baseDirectory);
            
            // Normalize paths for comparison (handle case sensitivity on different OS)
            if (!fullPath.StartsWith(baseFullPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException($"Path is outside the allowed directory: {path}");
            }
            
            return fullPath;
        }
        catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException)
        {
            throw new ArgumentException($"Invalid path format: {path}", ex);
        }
    }

    public async Task<McpJsonResponse> ListFilesAsync(string? directory = null, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Listing files in directory: {Directory}", directory ?? "root");

        try
        {
            var targetPath = string.IsNullOrEmpty(directory)
                ? _baseDirectory
                : GetFullPath(directory);

            if (!Directory.Exists(targetPath))
            {
                return CreateErrorResponse(requestId, -1, $"Directory not found: {directory}");
            }

            var files = Directory.GetFiles(targetPath)
                .Select(f =>
                {
                    try
                    {
                        var relativePath = Path.GetRelativePath(_baseDirectory, f);
                        // Normalize path separators for cross-platform compatibility
                        relativePath = relativePath.Replace(Path.DirectorySeparatorChar, '/');
                        return new
                        {
                            name = Path.GetFileName(f),
                            path = relativePath,
                            type = "file",
                            size = new FileInfo(f).Length,
                            modified = File.GetLastWriteTime(f)
                        };
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error processing file path: {FilePath}", f);
                        return null;
                    }
                })
                .Where(f => f != null)
                .ToList();

            var directories = Directory.GetDirectories(targetPath)
                .Select(d =>
                {
                    try
                    {
                        var relativePath = Path.GetRelativePath(_baseDirectory, d);
                        // Normalize path separators for cross-platform compatibility
                        relativePath = relativePath.Replace(Path.DirectorySeparatorChar, '/');
                        return new
                        {
                            name = Path.GetFileName(d),
                            path = relativePath,
                            type = "directory"
                        };
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error processing directory path: {DirectoryPath}", d);
                        return null;
                    }
                })
                .Where(d => d != null)
                .ToList();

            var result = new
            {
                files = files,
                directories = directories
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing files in directory: {Directory}", directory);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    public async Task<McpJsonResponse> ReadFileAsync(string path, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Reading file: {Path}", path);

        try
        {
            var fullPath = GetFullPath(path);

            if (!File.Exists(fullPath))
            {
                return CreateErrorResponse(requestId, -1, $"File not found: {path}");
            }

            var content = await File.ReadAllTextAsync(fullPath, cancellationToken);
            var fileInfo = new FileInfo(fullPath);

            var result = new
            {
                path = path,
                content = content,
                size = fileInfo.Length,
                modified = File.GetLastWriteTime(fullPath)
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading file: {Path}", path);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    public async Task<McpJsonResponse> WriteFileAsync(string path, string content, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Writing file: {Path}", path);

        try
        {
            var fullPath = GetFullPath(path);

            // Ensure directory exists
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(fullPath, content, cancellationToken);

            var result = new
            {
                path = path,
                success = true,
                size = content.Length
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing file: {Path}", path);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    public async Task<McpJsonResponse> GetFileInfoAsync(string path, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting file info: {Path}", path);

        try
        {
            var fullPath = GetFullPath(path);

            if (!File.Exists(fullPath) && !Directory.Exists(fullPath))
            {
                return CreateErrorResponse(requestId, -1, $"Path not found: {path}");
            }

            FileSystemInfo info;
            if (File.Exists(fullPath))
            {
                info = new FileInfo(fullPath);
            }
            else
            {
                info = new DirectoryInfo(fullPath);
            }

            var result = new
            {
                path = path,
                name = info.Name,
                type = info is FileInfo ? "file" : "directory",
                size = info is FileInfo fileInfo ? fileInfo.Length : (long?)null,
                created = info.CreationTime,
                modified = info.LastWriteTime,
                accessed = info.LastAccessTime
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting file info: {Path}", path);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    public async Task<McpJsonResponse> CreateDirectoryAsync(string path, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating directory: {Path}", path);

        try
        {
            var fullPath = GetFullPath(path);

            if (Directory.Exists(fullPath))
            {
                return CreateErrorResponse(requestId, -1, $"Directory already exists: {path}");
            }

            Directory.CreateDirectory(fullPath);

            var result = new
            {
                path = path,
                success = true
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating directory: {Path}", path);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    public async Task<McpJsonResponse> DeleteFileAsync(string path, string? requestId = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting file: {Path}", path);

        try
        {
            var fullPath = GetFullPath(path);

            if (!File.Exists(fullPath) && !Directory.Exists(fullPath))
            {
                return CreateErrorResponse(requestId, -1, $"Path not found: {path}");
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            else
            {
                Directory.Delete(fullPath, true);
            }

            var result = new
            {
                path = path,
                success = true
            };

            return CreateSuccessResponse(requestId, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file: {Path}", path);
            return CreateErrorResponse(requestId, -1, ex.Message);
        }
    }

    private McpJsonResponse CreateSuccessResponse(string? id, object? result)
    {
        return new McpJsonResponse
        {
            Jsonrpc = "2.0",
            Id = id,
            Result = result
        };
    }

    private McpJsonResponse CreateErrorResponse(string? id, int code, string message, object? data = null)
    {
        return new McpJsonResponse
        {
            Jsonrpc = "2.0",
            Id = id,
            Error = new McpJsonError
            {
                Code = code,
                Message = message,
                Data = data
            }
        };
    }
}


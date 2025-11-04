using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace McpArchitecture.Api.Controllers;

/// <summary>
/// Controller for MCP JSON-RPC 2.0 format requests
/// </summary>
[ApiController]
[Route("api/mcp/json")]
[Produces("application/json")]
public class McpJsonController : ControllerBase
{
    private readonly IFileServerMcpService _fileServerService;
    private readonly ILogger<McpJsonController> _logger;

    public McpJsonController(
        IFileServerMcpService fileServerService,
        ILogger<McpJsonController> logger)
    {
        _fileServerService = fileServerService ?? throw new ArgumentNullException(nameof(fileServerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Process MCP JSON-RPC 2.0 request
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(McpJsonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<McpJsonResponse>> ProcessJsonRequest([FromBody] McpJsonRequest request)
    {
        _logger.LogInformation("Received MCP JSON request: Method={Method}, Id={Id}", request.Method, request.Id);

        if (string.IsNullOrWhiteSpace(request.Method))
        {
            return BadRequest(new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32600,
                    Message = "Invalid Request: Method is required"
                }
            });
        }

        try
        {
            McpJsonResponse response = request.Method switch
            {
                "filesystem/list_files" => await HandleListFiles(request),
                "filesystem/read_file" => await HandleReadFile(request),
                "filesystem/write_file" => await HandleWriteFile(request),
                "filesystem/get_file_info" => await HandleGetFileInfo(request),
                "filesystem/create_directory" => await HandleCreateDirectory(request),
                "filesystem/delete_file" => await HandleDeleteFile(request),
                _ => new McpJsonResponse
                {
                    Jsonrpc = "2.0",
                    Id = request.Id,
                    Error = new McpJsonError
                    {
                        Code = -32601,
                        Message = $"Method not found: {request.Method}"
                    }
                }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing MCP JSON request: {Method}", request.Method);
            return Ok(new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32603,
                    Message = "Internal error",
                    Data = ex.Message
                }
            });
        }
    }

    private async Task<McpJsonResponse> HandleListFiles(McpJsonRequest request)
    {
        var directory = GetParameter<string>(request.Params, "directory");
        return await _fileServerService.ListFilesAsync(directory, request.Id);
    }

    private async Task<McpJsonResponse> HandleReadFile(McpJsonRequest request)
    {
        var path = GetParameter<string>(request.Params, "path");
        if (string.IsNullOrEmpty(path))
        {
            return new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32602,
                    Message = "Invalid params: path is required"
                }
            };
        }
        return await _fileServerService.ReadFileAsync(path, request.Id);
    }

    private async Task<McpJsonResponse> HandleWriteFile(McpJsonRequest request)
    {
        var path = GetParameter<string>(request.Params, "path");
        var content = GetParameter<string>(request.Params, "content");
        
        if (string.IsNullOrEmpty(path) || content == null)
        {
            return new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32602,
                    Message = "Invalid params: path and content are required"
                }
            };
        }
        return await _fileServerService.WriteFileAsync(path, content, request.Id);
    }

    private async Task<McpJsonResponse> HandleGetFileInfo(McpJsonRequest request)
    {
        var path = GetParameter<string>(request.Params, "path");
        if (string.IsNullOrEmpty(path))
        {
            return new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32602,
                    Message = "Invalid params: path is required"
                }
            };
        }
        return await _fileServerService.GetFileInfoAsync(path, request.Id);
    }

    private async Task<McpJsonResponse> HandleCreateDirectory(McpJsonRequest request)
    {
        var path = GetParameter<string>(request.Params, "path");
        if (string.IsNullOrEmpty(path))
        {
            return new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32602,
                    Message = "Invalid params: path is required"
                }
            };
        }
        return await _fileServerService.CreateDirectoryAsync(path, request.Id);
    }

    private async Task<McpJsonResponse> HandleDeleteFile(McpJsonRequest request)
    {
        var path = GetParameter<string>(request.Params, "path");
        if (string.IsNullOrEmpty(path))
        {
            return new McpJsonResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Error = new McpJsonError
                {
                    Code = -32602,
                    Message = "Invalid params: path is required"
                }
            };
        }
        return await _fileServerService.DeleteFileAsync(path, request.Id);
    }

    private T? GetParameter<T>(object? @params, string key)
    {
        if (@params == null) return default;

        try
        {
            // Handle JsonElement (from System.Text.Json deserialization)
            if (@params is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == JsonValueKind.Object && jsonElement.TryGetProperty(key, out var prop))
                {
                    return JsonSerializer.Deserialize<T>(prop.GetRawText());
                }
                return default;
            }

            // Handle Dictionary<string, object>
            if (@params is Dictionary<string, object> dict)
            {
                if (dict.TryGetValue(key, out var value))
                {
                    if (value is JsonElement je)
                    {
                        return JsonSerializer.Deserialize<T>(je.GetRawText());
                    }
                    if (value is T typedValue)
                    {
                        return typedValue;
                    }
                    // Try to convert
                    return (T)Convert.ChangeType(value, typeof(T));
                }
            }

            // Handle Dictionary<string, JsonElement>
            if (@params is Dictionary<string, JsonElement> jsonDict)
            {
                if (jsonDict.TryGetValue(key, out var jsonValue))
                {
                    return JsonSerializer.Deserialize<T>(jsonValue.GetRawText());
                }
            }

            // Try to serialize and deserialize as fallback
            var jsonString = JsonSerializer.Serialize(@params);
            var jsonDoc = JsonDocument.Parse(jsonString);
            if (jsonDoc.RootElement.TryGetProperty(key, out var property))
            {
                return JsonSerializer.Deserialize<T>(property.GetRawText());
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error parsing parameter {Key} from params", key);
        }

        return default;
    }
}


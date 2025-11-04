# MCP FileServer Integration Examples

This folder contains examples for testing the FileServer MCP integration using JSON-RPC 2.0 format.

## Available Methods

### FileServer MCP Methods

1. **filesystem/list_files** - List files and directories
2. **filesystem/read_file** - Read file contents
3. **filesystem/write_file** - Write file contents
4. **filesystem/get_file_info** - Get file/directory information
5. **filesystem/create_directory** - Create a directory
6. **filesystem/delete_file** - Delete a file or directory

## Example JSON Files

- `fileserver-list-files.json` - List files example
- `fileserver-read-file.json` - Read file example
- `fileserver-write-file.json` - Write file example
- `filesystem-get-info.json` - Get file info example
- `fileserver-create-directory.json` - Create directory example
- `fileserver-delete-file.json` - Delete file example

## Testing

### Using PowerShell Script

Run the test script:

```powershell
.\mcp-examples\test-fileserver-mcp.ps1
```

Or with custom base URL:

```powershell
.\mcp-examples\test-fileserver-mcp.ps1 -BaseUrl "http://localhost:5000"
```

### Using cURL

```bash
# List files
curl -X POST http://localhost:5000/api/mcp/json \
  -H "Content-Type: application/json" \
  -d @mcp-examples/fileserver-list-files.json

# Write file
curl -X POST http://localhost:5000/api/mcp/json \
  -H "Content-Type: application/json" \
  -d @mcp-examples/fileserver-write-file.json

# Read file
curl -X POST http://localhost:5000/api/mcp/json \
  -H "Content-Type: application/json" \
  -d @mcp-examples/fileserver-read-file.json
```

### Using PowerShell Invoke-RestMethod

```powershell
$request = Get-Content -Path "mcp-examples\fileserver-list-files.json" -Raw
Invoke-RestMethod -Uri "http://localhost:5000/api/mcp/json" `
  -Method Post `
  -Body $request `
  -ContentType "application/json"
```

## JSON-RPC 2.0 Format

All requests follow the JSON-RPC 2.0 specification:

```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-id",
  "method": "filesystem/list_files",
  "params": {
    "directory": ""
  }
}
```

Responses follow this format:

```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-id",
  "result": {
    "files": [...],
    "directories": [...]
  }
}
```

Or in case of error:

```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-id",
  "error": {
    "code": -32600,
    "message": "Invalid Request"
  }
}
```

## Error Codes

- `-32600` - Invalid Request
- `-32601` - Method not found
- `-32602` - Invalid params
- `-32603` - Internal error
- `-1` - Application-specific error

## Security

The FileServer MCP service is configured with a base directory to prevent access to files outside the allowed scope. The base directory is configured in `appsettings.json`:

```json
{
  "FileServer": {
    "BaseDirectory": "files"
  }
}
```

All file operations are restricted to this directory and its subdirectories.

## Integration with LLM

To integrate with an LLM that supports MCP:

1. Configure the LLM to use the API endpoint: `http://localhost:5000/api/mcp/json`
2. Send JSON-RPC 2.0 formatted requests
3. Handle JSON-RPC 2.0 formatted responses

The API supports all standard FileServer MCP methods for file operations.


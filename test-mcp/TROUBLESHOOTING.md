# MCP Inspector Troubleshooting

## Common Error: "Connection Error - Check if your MCP server is running and proxy token is correct"

This error occurs because the MCP Inspector is designed to work with MCP servers using SSE (Server-Sent Events) or stdio transport, but your API uses HTTP POST endpoints.

## Solutions

### Solution 1: Use Swagger UI Instead (Recommended for HTTP APIs)

Since your API uses HTTP REST endpoints, Swagger UI is better suited:

1. Start your API:
   ```powershell
   .\start.ps1
   ```

2. Open Swagger UI:
   ```
   http://localhost:5000/swagger
   ```

3. Test the `/api/mcp/json` endpoint directly

### Solution 2: Use Postman or cURL

Test your API using the provided examples:

**PowerShell Script:**
```powershell
.\mcp-examples\test-fileserver-mcp.ps1
```

**cURL:**
```bash
curl -X POST http://localhost:5000/api/mcp/json \
  -H "Content-Type: application/json" \
  -d @mcp-examples/fileserver-list-files.json
```

### Solution 3: Configure MCP Inspector for HTTP Transport

The MCP Inspector might support HTTP if configured correctly:

1. **Start Inspector without URL:**
   ```powershell
   npx --yes @modelcontextprotocol/inspector
   ```

2. **In the Browser UI:**
   - Look for "Transport Type" or "Connection Type"
   - Select "HTTP" or "REST" if available
   - Enter: `http://localhost:5000/api/mcp/json`
   - If there's a "Proxy Token" field, leave it empty or use a test token

3. **Alternative Format:**
   Try these URL formats:
   - `http://localhost:5000/api/mcp/json`
   - `http://localhost:5000`
   - `http://localhost:5000/api/mcp`

### Solution 4: Add SSE Endpoint (Advanced)

If you want to use the Inspector properly, you could add Server-Sent Events support:

This would require implementing an SSE endpoint in your API. This is more complex but would work with the Inspector.

## Quick Test: Verify Your API is Working

Before troubleshooting the Inspector, verify your API works:

```powershell
# Test the API directly
$body = @{
    jsonrpc = "2.0"
    id = "1"
    method = "filesystem/list_files"
    params = @{
        directory = ""
    }
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/mcp/json" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

If this works, your API is fine - the issue is with the Inspector connection.

## Alternative: Use MCP Inspector with HTTP Proxy

Some versions of the Inspector support HTTP through a proxy mode:

1. Start Inspector in proxy mode:
   ```powershell
   npx --yes @modelcontextprotocol/inspector --transport http
   ```

2. Or try:
   ```powershell
   npx --yes @modelcontextprotocol/inspector http://localhost:5000/api/mcp/json --transport http
   ```

## Recommended Workflow

For HTTP REST APIs like yours, use:

1. **Swagger UI** - Best for interactive testing
   - URL: `http://localhost:5000/swagger`
   - Test `/api/mcp/json` endpoint

2. **PowerShell Script** - Best for automated testing
   - Run: `.\mcp-examples\test-fileserver-mcp.ps1`

3. **Postman** - Best for API collection testing
   - Import: `client/examples/postman-collection.json`

## Why MCP Inspector Might Not Work

The MCP Inspector is designed for:
- **SSE Transport**: Server-Sent Events streaming
- **stdio Transport**: Standard input/output for CLI tools

Your API uses:
- **HTTP REST**: Standard POST requests

These are different protocols, which is why the Inspector has trouble connecting.

## Next Steps

1. **Verify API works** using the PowerShell test script
2. **Use Swagger UI** for interactive testing
3. **If you need Inspector**, consider implementing SSE transport (more complex)


# Quick Start - Testing Your MCP API

## ⚠️ Important: MCP Inspector Compatibility

The MCP Inspector is designed for MCP servers using SSE or stdio transport. Your API uses **HTTP REST**, which may not work directly with the Inspector.

## ✅ Recommended: Use Swagger UI

**This is the easiest way to test your API:**

1. **Start your API:**
   ```powershell
   .\start.ps1
   ```

2. **Open Swagger UI:**
   - Navigate to: `http://localhost:5000/swagger`
   - Find the `/api/mcp/json` endpoint
   - Click "Try it out"
   - Enter your JSON-RPC request
   - Click "Execute"

3. **Example Request:**
   ```json
   {
     "jsonrpc": "2.0",
     "id": "1",
     "method": "filesystem/list_files",
     "params": {
       "directory": ""
     }
   }
   ```

## Alternative: PowerShell Test Script

**Automated testing with examples:**

```powershell
.\mcp-examples\test-fileserver-mcp.ps1
```

This script tests all FileServer MCP methods automatically.

## Alternative: Postman

**Import the collection:**

1. Open Postman
2. Import → File
3. Select: `client/examples/postman-collection.json`
4. Set base URL: `http://localhost:5000`
5. Test endpoints

## If You Really Want to Use MCP Inspector

The Inspector may work if you configure it correctly:

1. **Start Inspector:**
   ```powershell
   npx --yes @modelcontextprotocol/inspector
   ```

2. **In Browser:**
   - Look for connection settings
   - Try transport type: "HTTP" or "REST"
   - URL: `http://localhost:5000/api/mcp/json`
   - Leave proxy token empty

3. **If it still doesn't work:**
   - This is expected - Inspector is for SSE/stdio, not HTTP REST
   - Use Swagger UI instead (it's better for REST APIs anyway)

## Quick Test: Verify API Works

Before using any tool, verify your API is working:

```powershell
$request = @{
    jsonrpc = "2.0"
    id = "1"
    method = "filesystem/list_files"
    params = @{ directory = "" }
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/mcp/json" `
    -Method Post `
    -Body $request `
    -ContentType "application/json"
```

If this returns a response, your API is working correctly!

## Summary

| Tool | Best For | Works With Your API? |
|------|----------|---------------------|
| **Swagger UI** | Interactive testing | ✅ Yes - Recommended |
| **PowerShell Script** | Automated testing | ✅ Yes |
| **Postman** | API collection testing | ✅ Yes |
| **MCP Inspector** | SSE/stdio MCP servers | ⚠️ May not work with HTTP REST |

**Recommendation:** Use Swagger UI for the best experience with your HTTP REST API.


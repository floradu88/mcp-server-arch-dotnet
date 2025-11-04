# MCP Inspector Configuration Guide

## How the MCP Inspector Works

The MCP Inspector is a web-based tool that runs a local web server and opens in your browser. It connects to your MCP API server to test endpoints interactively.

## Configuration Methods

### Method 1: Command Line Parameter (Recommended)

Pass the API URL directly when starting the inspector:

```powershell
npx --yes @modelcontextprotocol/inspector http://localhost:5000/api/mcp/json
```

**What happens:**
- Inspector starts on `http://localhost:3000` (or similar)
- Browser opens automatically
- API endpoint is pre-configured
- You can immediately start testing

### Method 2: Browser UI Configuration

If you start the inspector without a URL parameter:

```powershell
npx --yes @modelcontextprotocol/inspector
```

**Then in the browser:**

1. Navigate to the connection/configuration page
2. Look for "Server URL" or "MCP Server" field
3. Enter your API endpoint:
   ```
   http://localhost:5000/api/mcp/json
   ```
4. Click "Connect" or "Save"

### Method 3: Using the PowerShell Script

The provided script automatically passes the URL:

```powershell
.\test-mcp\start-inspector.ps1
```

Or with a custom URL:

```powershell
.\test-mcp\start-inspector.ps1 -ApiUrl "https://localhost:5001/api/mcp/json"
```

## API Endpoint URLs

Your MCP Architecture API endpoints are:

- **HTTP (Development)**: `http://localhost:5000/api/mcp/json`
- **HTTPS (Production)**: `https://localhost:5001/api/mcp/json`

## Important Notes

1. **API Server Must Be Running**: 
   - Start your API first with `.\start.ps1`
   - The Inspector needs the API to be accessible

2. **CORS Configuration**:
   - Your API has CORS enabled
   - If you see CORS errors, check `McpArchitecture.Api/Program.cs`

3. **Port Configuration**:
   - Default API ports: 5000 (HTTP), 5001 (HTTPS)
   - If you changed ports, update the URL accordingly

## Troubleshooting

### Inspector Won't Connect

1. **Check API is running**:
   ```powershell
   # Test API directly
   Invoke-RestMethod -Uri "http://localhost:5000/api/mcp/json" `
     -Method Post `
     -Body '{"jsonrpc":"2.0","id":"test","method":"test","params":{}}' `
     -ContentType "application/json"
   ```

2. **Check URL format**:
   - Must be the full endpoint: `http://localhost:5000/api/mcp/json`
   - Not just: `http://localhost:5000`

3. **Check firewall/antivirus**:
   - May be blocking connections
   - Temporarily disable to test

### Inspector Shows "Connection Failed"

1. Verify API is accessible:
   ```powershell
   curl http://localhost:5000/api/mcp/json
   ```

2. Check API logs for errors

3. Try HTTP instead of HTTPS if using self-signed certificates

### Methods Not Showing

If the Inspector connects but doesn't show methods:

1. Verify the endpoint is correct: `/api/mcp/json`
2. Check API controller is registered in `Program.cs`
3. Review API logs for errors
4. Try a test request:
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

## Browser Configuration Steps

If you need to configure in the browser manually:

1. **Open Inspector**: Usually at `http://localhost:3000`

2. **Find Settings/Configuration**:
   - Look for gear icon ⚙️
   - Or "Connection" / "Server" tab
   - Or initial setup screen

3. **Enter Server URL**:
   ```
   http://localhost:5000/api/mcp/json
   ```

4. **Save/Connect**:
   - Click "Connect", "Save", or "Apply"
   - Inspector will attempt to connect

5. **Verify**:
   - Should show available methods
   - Should show connection status as "Connected"

## Example Workflow

1. **Terminal 1** - Start API:
   ```powershell
   .\start.ps1
   ```

2. **Terminal 2** - Start Inspector:
   ```powershell
   .\test-mcp\start-inspector.ps1
   ```

3. **Browser** - Should open automatically with:
   - Inspector UI loaded
   - Connected to your API
   - Methods available for testing

4. **Test** - Use the Inspector UI to:
   - Select a method (e.g., `filesystem/list_files`)
   - Fill in parameters
   - Execute and view results

## Alternative: Manual Browser Testing

If the Inspector doesn't work, you can test directly:

1. **Swagger UI**: `http://localhost:5000/swagger`
2. **Postman**: Import collection from `client/examples/postman-collection.json`
3. **cURL/PowerShell**: Use examples in `client/examples/`


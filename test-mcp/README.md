# MCP Inspector Test Setup

This folder contains tools and scripts for testing the MCP Architecture API using the MCP Inspector.

## Quick Start (Recommended)

**For HTTP REST APIs, Swagger UI works better than MCP Inspector:**

1. Start API: `.\start.ps1`
2. Open: `http://localhost:5000/swagger`
3. Test `/api/mcp/json` endpoint

See `QUICK-START.md` for details.

## Prerequisites

- Node.js and npm installed (for MCP Inspector)
- PowerShell (Windows) or bash (Linux/Mac)
- The MCP Architecture API server running

## What is MCP Inspector?

The MCP Inspector is a web-based tool that allows you to:
- Test MCP server endpoints interactively
- Send JSON-RPC 2.0 requests
- View responses and debug issues
- Explore available methods and capabilities

**Note:** The MCP Inspector is designed for MCP servers using SSE or stdio transport. Your API uses HTTP REST, so you may need to use alternative testing methods (see Troubleshooting below).

## Setup

1. Ensure the MCP Architecture API is running:
   ```powershell
   .\start.ps1
   ```

2. The API should be accessible at:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`

## Usage

### Option 1: Using PowerShell Script (Windows)

Run the PowerShell script:

```powershell
.\test-mcp\start-inspector.ps1
```

This will:
- Start the MCP Inspector web server
- Open it in your browser automatically
- Pre-configure it with your API endpoint

### Option 2: Manual Start via Command Line

Run the npx command directly:

```powershell
npx --yes @modelcontextprotocol/inspector http://localhost:5000/api/mcp/json
```

Or for HTTPS:

```powershell
npx --yes @modelcontextprotocol/inspector https://localhost:5001/api/mcp/json
```

### Option 3: Configure in Browser UI

If the Inspector opens without a pre-configured URL, or you want to change it:

1. **Start the Inspector** (without URL parameter):
   ```powershell
   npx --yes @modelcontextprotocol/inspector
   ```

2. **In the Browser**:
   - The Inspector will open at `http://localhost:3000` (or similar port)
   - Look for a configuration section or connection settings
   - Enter your API endpoint URL:
     - `http://localhost:5000/api/mcp/json` (HTTP)
     - `https://localhost:5001/api/mcp/json` (HTTPS)
   - Click "Connect" or "Save"

3. **Verify Connection**:
   - The Inspector should show available methods
   - You should see methods like `filesystem/list_files`, `filesystem/read_file`, etc.

## Testing FileServer MCP Methods

Once the inspector is running, you can test these methods:

1. **filesystem/list_files** - List files and directories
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

2. **filesystem/read_file** - Read file contents
   ```json
   {
     "jsonrpc": "2.0",
     "id": "2",
     "method": "filesystem/read_file",
     "params": {
       "path": "test.txt"
     }
   }
   ```

3. **filesystem/write_file** - Write file contents
   ```json
   {
     "jsonrpc": "2.0",
     "id": "3",
     "method": "filesystem/write_file",
     "params": {
       "path": "test.txt",
       "content": "Hello from MCP!"
     }
   }
   ```

4. **filesystem/get_file_info** - Get file information
   ```json
   {
     "jsonrpc": "2.0",
     "id": "4",
     "method": "filesystem/get_file_info",
     "params": {
       "path": "test.txt"
     }
   }
   ```

5. **filesystem/create_directory** - Create a directory
   ```json
   {
     "jsonrpc": "2.0",
     "id": "5",
     "method": "filesystem/create_directory",
     "params": {
       "path": "test-folder"
     }
   }
   ```

6. **filesystem/delete_file** - Delete a file or directory
   ```json
   {
     "jsonrpc": "2.0",
     "id": "6",
     "method": "filesystem/delete_file",
     "params": {
       "path": "test.txt"
     }
   }
   ```

## Example Test Flow

1. Start the API server: `.\start.ps1`
2. Start the MCP Inspector: `.\test-mcp\start-inspector.ps1`
3. In the inspector, try:
   - List files (should show empty or existing files)
   - Write a file with content
   - Read the file back
   - Get file info
   - Create a directory
   - List files again to see the new directory

## Troubleshooting

### Connection Error - "Check if your MCP server is running and proxy token is correct"

**This is a common issue.** The MCP Inspector expects SSE or stdio transport, but your API uses HTTP REST.

**Solutions:**
1. **Use Swagger UI instead** (recommended):
   - Start API: `.\start.ps1`
   - Open: `http://localhost:5000/swagger`
   - Test `/api/mcp/json` endpoint

2. **Use PowerShell test script**:
   ```powershell
   .\mcp-examples\test-fileserver-mcp.ps1
   ```

3. **See detailed troubleshooting**: `test-mcp/TROUBLESHOOTING.md`

### Inspector won't connect

- Ensure the API server is running
- Check the URL is correct (http://localhost:5000/api/mcp/json)
- Verify no firewall is blocking the connection
- **Note:** Inspector may not work with HTTP REST endpoints - use Swagger UI instead

### Methods not found

- Ensure you're using the correct method names (e.g., `filesystem/list_files`)
- Check the API server logs for errors

### CORS errors

- The API has CORS enabled, but if you see issues, check the API logs
- Try accessing via HTTP instead of HTTPS

## Configuration

### Changing the API URL

You can modify the inspector URL in several ways:

**1. Via PowerShell script parameter:**
```powershell
.\test-mcp\start-inspector.ps1 -ApiUrl "https://localhost:5001/api/mcp/json"
```

**2. Edit the script default:**
Open `test-mcp/start-inspector.ps1` and change:
```powershell
[string]$ApiUrl = "http://localhost:5000/api/mcp/json"
```

**3. In the browser UI:**
Once the Inspector opens, you can change the server URL in the connection settings.

### Browser Configuration

If the Inspector opens without your API URL configured:

1. The Inspector UI should open at `http://localhost:3000` (or similar)
2. Look for a "Server URL" or "Connection" field
3. Enter: `http://localhost:5000/api/mcp/json`
4. Click "Connect" or "Save"

See `CONFIGURATION.md` for detailed configuration instructions.

## Additional Resources

- MCP Protocol Documentation: https://modelcontextprotocol.io
- MCP Inspector: https://github.com/modelcontextprotocol/inspector
- Example JSON files: See `../mcp-examples/` folder


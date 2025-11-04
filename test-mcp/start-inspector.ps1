# Start MCP Inspector for Testing MCP Architecture API
# This script launches the MCP Inspector tool to test the FileServer MCP integration

param(
    [string]$ApiUrl = "http://localhost:5000/api/mcp/json",
    [switch]$Help
)

if ($Help) {
    Write-Host "MCP Inspector Start Script"
    Write-Host "========================="
    Write-Host ""
    Write-Host "Usage:"
    Write-Host "  .\test-mcp\start-inspector.ps1 [-ApiUrl <url>] [-Help]"
    Write-Host ""
    Write-Host "Parameters:"
    Write-Host "  -ApiUrl   MCP API endpoint URL. Default: http://localhost:5000/api/mcp/json"
    Write-Host "  -Help     Show this help message"
    Write-Host ""
    Write-Host "Examples:"
    Write-Host "  .\test-mcp\start-inspector.ps1"
    Write-Host "  .\test-mcp\start-inspector.ps1 -ApiUrl https://localhost:5001/api/mcp/json"
    Write-Host ""
    exit 0
}

Write-Host "MCP Inspector Launcher"
Write-Host "====================="
Write-Host ""

# Check if Node.js is installed
try {
    $nodeVersion = node --version
    Write-Host "Node.js found: $nodeVersion"
}
catch {
    Write-Host "Error: Node.js is not installed or not in PATH"
    Write-Host "Please install Node.js from https://nodejs.org/"
    exit 1
}

# Check if npm is installed
try {
    $npmVersion = npm --version
    Write-Host "npm found: $npmVersion"
}
catch {
    Write-Host "Error: npm is not installed or not in PATH"
    exit 1
}

Write-Host ""
Write-Host "API Endpoint: $ApiUrl"
Write-Host ""

# Test if API is accessible
Write-Host "Testing API connection..."
try {
    $null = Invoke-WebRequest -Uri $ApiUrl -Method Post `
        -Body '{"jsonrpc":"2.0","id":"test","method":"test","params":{}}' `
        -ContentType "application/json" `
        -UseBasicParsing `
        -ErrorAction Stop
    
    Write-Host "API is accessible"
}
catch {
    Write-Host "Warning: Could not connect to API at $ApiUrl"
    Write-Host "  Make sure the API server is running (use .\start.ps1)"
    Write-Host "  Continuing anyway..."
}

Write-Host ""
Write-Host "Starting MCP Inspector..."
Write-Host "This will open in your default browser"
Write-Host ""
Write-Host "Press Ctrl+C to stop the inspector"
Write-Host ""

# Start the MCP Inspector
try {
    npx --yes @modelcontextprotocol/inspector $ApiUrl
}
catch {
    Write-Host ""
    Write-Host "Error starting MCP Inspector:"
    Write-Host $_.Exception.Message
    Write-Host ""
    Write-Host "Trying to install and run..."
    
    # Try installing first
    npm install -g @modelcontextprotocol/inspector
    if ($LASTEXITCODE -eq 0) {
        npx @modelcontextprotocol/inspector $ApiUrl
    }
    else {
        Write-Host "Failed to install MCP Inspector"
        Write-Host "You can try installing manually:"
        Write-Host "  npm install -g @modelcontextprotocol/inspector"
        exit 1
    }
}


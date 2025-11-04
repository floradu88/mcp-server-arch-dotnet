# Start MCP Architecture API Server
# This script starts the ASP.NET Core Web API

param(
    [string]$Environment = "Development",
    [string]$Port = "",
    [switch]$Help
)

if ($Help) {
    Write-Host "MCP Architecture API - Start Script" -ForegroundColor Green
    Write-Host "====================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Usage:" -ForegroundColor Yellow
    Write-Host "  .\start.ps1 [-Environment Development|Production] [-Port <port>] [-Help]"
    Write-Host ""
    Write-Host "Parameters:" -ForegroundColor Yellow
    Write-Host "  -Environment   Environment to run (Development, Production). Default: Development"
    Write-Host "  -Port          Custom port to use (overrides launchSettings.json)"
    Write-Host "  -Help          Show this help message"
    Write-Host ""
    Write-Host "Examples:" -ForegroundColor Yellow
    Write-Host "  .\start.ps1"
    Write-Host "  .\start.ps1 -Environment Production"
    Write-Host "  .\start.ps1 -Port 5002"
    Write-Host ""
    exit 0
}

Write-Host "Starting MCP Architecture API..." -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green
Write-Host ""

# Check if API project exists
$apiProjectPath = "McpArchitecture.Api\McpArchitecture.Api.csproj"
if (-not (Test-Path $apiProjectPath)) {
    Write-Host "Error: API project not found at $apiProjectPath" -ForegroundColor Red
    Write-Host "Please ensure you are in the project root directory." -ForegroundColor Red
    exit 1
}

# Set environment variable
$env:ASPNETCORE_ENVIRONMENT = $Environment
Write-Host "Environment: $Environment" -ForegroundColor Cyan

# Set port if specified
if ($Port -ne "") {
    $env:ASPNETCORE_URLS = "http://localhost:$Port"
    Write-Host "Port: $Port" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build $apiProjectPath --no-incremental

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed. Please fix errors before starting the server." -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Starting API server..." -ForegroundColor Yellow
Write-Host ""
Write-Host "Swagger UI URLs:" -ForegroundColor Cyan
Write-Host "  HTTP:  http://localhost:5000/swagger" -ForegroundColor Green
Write-Host "  HTTPS: https://localhost:5001/swagger" -ForegroundColor Green
Write-Host ""
Write-Host "API Base URLs:" -ForegroundColor Cyan
Write-Host "  HTTP:  http://localhost:5000" -ForegroundColor Green
Write-Host "  HTTPS: https://localhost:5001" -ForegroundColor Green
Write-Host ""
Write-Host "Note: If you see SSL certificate errors, use HTTP or run:" -ForegroundColor Yellow
Write-Host "  dotnet dev-certs https --trust" -ForegroundColor Yellow
Write-Host ""
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""

# Change to API directory and run
Set-Location "McpArchitecture.Api"
try {
    dotnet run
}
finally {
    # Return to original directory
    Set-Location ..
}


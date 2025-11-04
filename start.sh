#!/bin/bash
# Start MCP Architecture API Server
# This script starts the ASP.NET Core Web API

ENVIRONMENT=${1:-Development}
PORT=${2:-""}

echo "Starting MCP Architecture API..."
echo "================================"
echo ""

# Check if API project exists
API_PROJECT_PATH="McpArchitecture.Api/McpArchitecture.Api.csproj"
if [ ! -f "$API_PROJECT_PATH" ]; then
    echo "Error: API project not found at $API_PROJECT_PATH"
    echo "Please ensure you are in the project root directory."
    exit 1
fi

# Set environment variable
export ASPNETCORE_ENVIRONMENT=$ENVIRONMENT
echo "Environment: $ENVIRONMENT"

# Set port if specified
if [ -n "$PORT" ]; then
    export ASPNETCORE_URLS="http://localhost:$PORT"
    echo "Port: $PORT"
fi

echo ""
echo "Building project..."
dotnet build "$API_PROJECT_PATH" --no-incremental

if [ $? -ne 0 ]; then
    echo "Build failed. Please fix errors before starting the server."
    exit 1
fi

echo ""
echo "Starting API server..."
echo "Swagger UI will be available at: https://localhost:5001/swagger"
echo "API will be available at: https://localhost:5001"
echo ""
echo "Press Ctrl+C to stop the server"
echo ""

# Change to API directory and run
cd McpArchitecture.Api
dotnet run
cd ..


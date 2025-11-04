# MCP Architecture - Client Testing Guide

This folder contains instructions and examples for creating clients to test the MCP Architecture server.

## Server Endpoints

The MCP API server provides the following endpoints:

- **POST** `/api/mcp/request` - Process an MCP request
- **POST** `/api/mcp/message` - Process an MCP message
- **GET** `/api/mcp/resources` - Get all available resources
- **GET** `/api/mcp/resources/{id}` - Get a specific resource by ID
- **POST** `/api/mcp/resources` - Register a new resource

## Base URL

- **Development**: `https://localhost:5001` or `http://localhost:5000`
- **Production**: Configure in `appsettings.json`

## Quick Start

### Option 1: Using Swagger UI (Easiest)

1. Start the MCP API server
2. Navigate to `https://localhost:5001/swagger`
3. Use the interactive Swagger UI to test all endpoints

### Option 2: Using cURL

See `examples/curl-examples.md` for cURL command examples.

### Option 3: Using .NET Client

See `examples/dotnet-client-example.md` for a complete .NET client example.

### Option 4: Using PowerShell

See `examples/powershell-examples.md` for PowerShell testing examples.

### Option 5: Using Postman

See `examples/postman-collection.json` for a Postman collection you can import.

## Testing Scenarios

### 1. Test Resource Management

```bash
# Get all resources
GET /api/mcp/resources

# Get specific resource
GET /api/mcp/resources/resource-1

# Register new resource
POST /api/mcp/resources
{
  "name": "Test Resource",
  "type": "test",
  "uri": "test://resource",
  "description": "A test resource"
}
```

### 2. Test MCP Request Processing

```bash
POST /api/mcp/request
{
  "method": "process",
  "parameters": {
    "query": "test query",
    "context": "test context"
  }
}
```

### 3. Test MCP Message Processing

```bash
POST /api/mcp/message
{
  "type": "query",
  "content": "Hello from client",
  "source": "test-client",
  "destination": "agentic-ai"
}
```

## Authentication

Currently, the API does not require authentication. For production, you should add authentication middleware.

## Error Handling

The API returns standard HTTP status codes:
- `200 OK` - Success
- `400 Bad Request` - Invalid request data
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

Error responses include:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "An error occurred while processing your request.",
  "status": 500,
  "traceId": "00-..."
}
```

## Next Steps

1. Review the examples in the `examples/` folder
2. Choose your preferred client method
3. Start testing the API endpoints
4. Integrate with your LLM application


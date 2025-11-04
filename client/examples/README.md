# MCP API Client Examples

This folder contains various examples for testing the MCP Architecture API server.

## Available Examples

1. **curl-examples.md** - Command-line examples using cURL
2. **dotnet-client-example.md** - Complete .NET client implementation
3. **powershell-examples.md** - PowerShell scripts for testing
4. **postman-collection.json** - Postman collection for API testing

## Quick Start

### Using cURL (Linux/Mac/Git Bash)

```bash
# Get all resources
curl -k https://localhost:5001/api/mcp/resources
```

### Using PowerShell (Windows)

```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/mcp/resources" -SkipCertificateCheck
```

### Using .NET Client

See `dotnet-client-example.md` for complete code examples.

### Using Postman

1. Import `postman-collection.json` into Postman
2. Set the `baseUrl` variable to your server URL
3. Start testing the endpoints

## Prerequisites

Before running any examples:

1. Ensure the MCP API server is running
2. Note the server URL (default: `https://localhost:5001`)
3. For development, SSL certificate validation may need to be skipped

## Choosing the Right Example

- **Quick testing**: Use cURL or PowerShell examples
- **Integration testing**: Use the .NET client example
- **Interactive testing**: Use Postman collection
- **Automated testing**: Use PowerShell script from `powershell-examples.md`


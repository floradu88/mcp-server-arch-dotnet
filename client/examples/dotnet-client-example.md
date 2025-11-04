# .NET Client Example for MCP API

## Create a Console Client

### Step 1: Create a New Console Project

```bash
dotnet new console -n McpClientTest
cd McpClientTest
```

### Step 2: Add Required Packages

```bash
dotnet add package Microsoft.Extensions.Http
dotnet add package Newtonsoft.Json
```

### Step 3: Create the Client Code

Create `Program.cs`:

```csharp
using System.Net.Http.Json;
using System.Text.Json;

namespace McpClientTest;

public class Program
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    static async Task Main(string[] args)
    {
        // Configure base address (change if needed)
        _httpClient.BaseAddress = new Uri("https://localhost:5001");
        
        // Skip SSL certificate validation for development
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://localhost:5001")
        };

        Console.WriteLine("MCP Client Test");
        Console.WriteLine("==============\n");

        try
        {
            // Test 1: Get all resources
            await TestGetAllResources();

            // Test 2: Get specific resource
            await TestGetResource("resource-1");

            // Test 3: Register new resource
            await TestRegisterResource();

            // Test 4: Process MCP request
            await TestProcessRequest();

            // Test 5: Process MCP message
            await TestProcessMessage();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task TestGetAllResources()
    {
        Console.WriteLine("1. Getting all resources...");
        var response = await _httpClient.GetAsync("/api/mcp/resources");
        response.EnsureSuccessStatusCode();
        
        var resources = await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
        Console.WriteLine($"   Success! Retrieved resources.\n");
    }

    static async Task TestGetResource(string resourceId)
    {
        Console.WriteLine($"2. Getting resource: {resourceId}...");
        var response = await _httpClient.GetAsync($"/api/mcp/resources/{resourceId}");
        response.EnsureSuccessStatusCode();
        
        var resource = await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
        Console.WriteLine($"   Success! Retrieved resource.\n");
    }

    static async Task TestRegisterResource()
    {
        Console.WriteLine("3. Registering new resource...");
        var resource = new
        {
            name = "Test Resource from Client",
            type = "test",
            uri = "test://client-resource",
            description = "Resource created by test client"
        };

        var response = await _httpClient.PostAsJsonAsync("/api/mcp/resources", resource, _jsonOptions);
        response.EnsureSuccessStatusCode();
        
        var createdResource = await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
        Console.WriteLine($"   Success! Resource registered.\n");
    }

    static async Task TestProcessRequest()
    {
        Console.WriteLine("4. Processing MCP request...");
        var request = new
        {
            method = "process",
            parameters = new Dictionary<string, object>
            {
                { "query", "Test query from client" },
                { "context", "Test context" }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("/api/mcp/request", request, _jsonOptions);
        response.EnsureSuccessStatusCode();
        
        var result = await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
        Console.WriteLine($"   Success! Request processed.\n");
    }

    static async Task TestProcessMessage()
    {
        Console.WriteLine("5. Processing MCP message...");
        var message = new
        {
            type = "query",
            content = "Hello from .NET client",
            source = "dotnet-client",
            destination = "agentic-ai"
        };

        var response = await _httpClient.PostAsJsonAsync("/api/mcp/message", message, _jsonOptions);
        response.EnsureSuccessStatusCode();
        
        var result = await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
        Console.WriteLine($"   Success! Message processed.\n");
    }
}
```

### Step 4: Update Project File

Update `McpClientTest.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Http" Version="8.0.0" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
  </ItemGroup>

</Project>
```

### Step 5: Run the Client

```bash
dotnet run
```

## Create a Reusable Client Class

For better organization, create a dedicated client class:

### Create `McpApiClient.cs`:

```csharp
using System.Net.Http.Json;
using System.Text.Json;

namespace McpClientTest;

public class McpApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public McpApiClient(string baseUrl)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(baseUrl)
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    public async Task<IEnumerable<dynamic>> GetResourcesAsync()
    {
        var response = await _httpClient.GetAsync("/api/mcp/resources");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<dynamic>>(_jsonOptions) 
            ?? Enumerable.Empty<dynamic>();
    }

    public async Task<dynamic?> GetResourceAsync(string resourceId)
    {
        var response = await _httpClient.GetAsync($"/api/mcp/resources/{resourceId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions);
    }

    public async Task<dynamic> RegisterResourceAsync(object resource)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/mcp/resources", resource, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions) 
            ?? throw new Exception("Failed to deserialize response");
    }

    public async Task<dynamic> ProcessRequestAsync(object request)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/mcp/request", request, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions) 
            ?? throw new Exception("Failed to deserialize response");
    }

    public async Task<dynamic> ProcessMessageAsync(object message)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/mcp/message", message, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<dynamic>(_jsonOptions) 
            ?? throw new Exception("Failed to deserialize response");
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
```

## Usage Example

```csharp
using var client = new McpApiClient("https://localhost:5001");

// Get all resources
var resources = await client.GetResourcesAsync();
Console.WriteLine($"Found {resources.Count()} resources");

// Process a request
var request = new
{
    method = "process",
    parameters = new { query = "test" }
};
var response = await client.ProcessRequestAsync(request);
Console.WriteLine($"Response: {response}");
```


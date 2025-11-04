using McpArchitecture.Application;
using McpArchitecture.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/mcp-architecture-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "MCP Architecture API",
        Version = "v1",
        Description = "Model Context Protocol Architecture - Agentic AI Service"
    });
});

// Add application layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger in all environments (can be restricted to Development if needed)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MCP Architecture API v1");
    c.RoutePrefix = "swagger"; // Set Swagger UI at the root /swagger
    c.DisplayRequestDuration();
});

// Note: HTTPS redirection can cause issues with self-signed certificates in development
// Consider removing or configuring SSL certificate trust for development
if (app.Environment.IsDevelopment())
{
    // In development, allow both HTTP and HTTPS
    app.UseCors("AllowAll");
}
else
{
    app.UseHttpsRedirection();
    app.UseCors("AllowAll");
}

app.UseAuthorization();
app.MapControllers();

// Initialize Agentic AI Service
using (var scope = app.Services.CreateScope())
{
    var agenticAiService = scope.ServiceProvider.GetRequiredService<McpArchitecture.Domain.Interfaces.IAgenticAiService>();
    try
    {
        await agenticAiService.InitializeAsync();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error initializing Agentic AI Service");
    }
}

Log.Information("MCP Architecture API started");

await app.RunAsync();


# Script to add required NuGet packages to projects

param(
    [string]$SolutionName = "McpArchitecture.sln"
)

Write-Host "Adding NuGet packages to projects..." -ForegroundColor Green

# API project packages
Write-Host "Adding packages to API project..." -ForegroundColor Yellow
dotnet add McpArchitecture.Api/McpArchitecture.Api.csproj package Swashbuckle.AspNetCore
dotnet add McpArchitecture.Api/McpArchitecture.Api.csproj package Microsoft.AspNetCore.OpenApi
dotnet add McpArchitecture.Api/McpArchitecture.Api.csproj package Serilog.AspNetCore
dotnet add McpArchitecture.Api/McpArchitecture.Api.csproj package Serilog.Sinks.Console
dotnet add McpArchitecture.Api/McpArchitecture.Api.csproj package Serilog.Sinks.File

# Infrastructure project packages
Write-Host "Adding packages to Infrastructure project..." -ForegroundColor Yellow
dotnet add McpArchitecture.Infrastructure/McpArchitecture.Infrastructure.csproj package Microsoft.Extensions.Http
dotnet add McpArchitecture.Infrastructure/McpArchitecture.Infrastructure.csproj package Microsoft.Extensions.Configuration.Abstractions
dotnet add McpArchitecture.Infrastructure/McpArchitecture.Infrastructure.csproj package Newtonsoft.Json

# Application project packages
Write-Host "Adding packages to Application project..." -ForegroundColor Yellow
dotnet add McpArchitecture.Application/McpArchitecture.Application.csproj package Microsoft.Extensions.DependencyInjection.Abstractions
dotnet add McpArchitecture.Application/McpArchitecture.Application.csproj package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add McpArchitecture.Application/McpArchitecture.Application.csproj package FluentValidation.AspNetCore

# Restore packages
Write-Host "Restoring packages..." -ForegroundColor Yellow
dotnet restore $SolutionName

Write-Host "`nPackages added successfully!" -ForegroundColor Green


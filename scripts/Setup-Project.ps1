# Setup script for MCP Architecture Project
# This script creates the solution and all projects

param(
    [string]$ProjectName = "McpArchitecture",
    [string]$SolutionName = "McpArchitecture.sln"
)

Write-Host "Creating MCP Architecture Project..." -ForegroundColor Green

# Create solution
Write-Host "Creating solution file..." -ForegroundColor Yellow
dotnet new sln -n $SolutionName

# Create projects
$projects = @(
    @{ Name = "$ProjectName.Domain"; Type = "classlib" },
    @{ Name = "$ProjectName.Application"; Type = "classlib" },
    @{ Name = "$ProjectName.Infrastructure"; Type = "classlib" },
    @{ Name = "$ProjectName.Api"; Type = "webapi" }
)

foreach ($project in $projects) {
    Write-Host "Creating project: $($project.Name)..." -ForegroundColor Yellow
    dotnet new $project.Type -n $project.Name -o $project.Name
    
    # Add to solution
    dotnet sln $SolutionName add "$($project.Name)/$($project.Name).csproj"
}

# Add project references
Write-Host "Adding project references..." -ForegroundColor Yellow

# Application references Domain
dotnet add "$ProjectName.Application/$ProjectName.Application.csproj" reference "$ProjectName.Domain/$ProjectName.Domain.csproj"

# Infrastructure references Domain and Application
dotnet add "$ProjectName.Infrastructure/$ProjectName.Infrastructure.csproj" reference "$ProjectName.Domain/$ProjectName.Domain.csproj"
dotnet add "$ProjectName.Infrastructure/$ProjectName.Infrastructure.csproj" reference "$ProjectName.Application/$ProjectName.Application.csproj"

# API references all layers
dotnet add "$ProjectName.Api/$ProjectName.Api.csproj" reference "$ProjectName.Domain/$ProjectName.Domain.csproj"
dotnet add "$ProjectName.Api/$ProjectName.Api.csproj" reference "$ProjectName.Application/$ProjectName.Application.csproj"
dotnet add "$ProjectName.Api/$ProjectName.Api.csproj" reference "$ProjectName.Infrastructure/$ProjectName.Infrastructure.csproj"

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $SolutionName

Write-Host "`nProject setup completed successfully!" -ForegroundColor Green
Write-Host "Solution: $SolutionName" -ForegroundColor Cyan
Write-Host "You can now open the solution in Visual Studio 2022" -ForegroundColor Cyan


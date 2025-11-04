# MCP API Test Script
# This script tests all MCP API endpoints
param(
    [string]$BaseUrl = "https://localhost:5001"
)

# Skip SSL certificate validation (Development only!)
if (-not ([System.Management.Automation.PSTypeName]'ServerCertificateValidationCallback').Type)
{
    $certCallback = @"
        using System;
        using System.Net;
        using System.Net.Security;
        using System.Security.Cryptography.X509Certificates;
        public class ServerCertificateValidationCallback
        {
            public static void Ignore()
            {
                if(ServicePointManager.ServerCertificateValidationCallback == null)
                {
                    ServicePointManager.ServerCertificateValidationCallback += 
                        delegate
                        (
                            Object obj, 
                            X509Certificate certificate, 
                            X509Chain chain, 
                            SslPolicyErrors errors
                        )
                        {
                            return true;
                        };
                }
            }
        }
"@
    Add-Type $certCallback
}
[ServerCertificateValidationCallback]::Ignore()

Write-Host "MCP API Test Script" -ForegroundColor Green
Write-Host "===================" -ForegroundColor Green
Write-Host "Base URL: $BaseUrl" -ForegroundColor Cyan
Write-Host ""

# Test 1: Get all resources
Write-Host "1. Getting all resources..." -ForegroundColor Yellow
try {
    $resources = Invoke-RestMethod -Uri "$BaseUrl/api/mcp/resources" `
        -Method Get `
        -ContentType "application/json" `
        -SkipCertificateCheck
    Write-Host "   ✓ Success! Found $($resources.Count) resources" -ForegroundColor Green
    $resources | ConvertTo-Json -Depth 5 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 2: Get specific resource
Write-Host "2. Getting resource 'resource-1'..." -ForegroundColor Yellow
try {
    $resource = Invoke-RestMethod -Uri "$BaseUrl/api/mcp/resources/resource-1" `
        -Method Get `
        -ContentType "application/json" `
        -SkipCertificateCheck
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $resource | ConvertTo-Json -Depth 5 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 3: Register new resource
Write-Host "3. Registering new resource..." -ForegroundColor Yellow
try {
    $newResource = @{
        name = "PowerShell Test Resource"
        type = "test"
        uri = "test://powershell-resource"
        description = "Resource created via PowerShell test script at $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
    } | ConvertTo-Json

    $created = Invoke-RestMethod -Uri "$BaseUrl/api/mcp/resources" `
        -Method Post `
        -Body $newResource `
        -ContentType "application/json" `
        -SkipCertificateCheck
    Write-Host "   ✓ Success! Resource ID: $($created.id)" -ForegroundColor Green
    $created | ConvertTo-Json -Depth 5 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 4: Process request
Write-Host "4. Processing MCP request..." -ForegroundColor Yellow
try {
    $request = @{
        method = "process"
        parameters = @{
            query = "Test query from PowerShell"
            context = "Test context"
        }
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$BaseUrl/api/mcp/request" `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 5 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 5: Process message
Write-Host "5. Processing MCP message..." -ForegroundColor Yellow
try {
    $message = @{
        type = "query"
        content = "Hello from PowerShell test script"
        source = "powershell-test-client"
        destination = "agentic-ai"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$BaseUrl/api/mcp/message" `
        -Method Post `
        -Body $message `
        -ContentType "application/json" `
        -SkipCertificateCheck
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 5 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Test completed!" -ForegroundColor Green
Write-Host ""
$usage = "Usage: .\test-mcp-api.ps1 [-BaseUrl http://localhost:5000]"
Write-Host $usage -ForegroundColor Cyan


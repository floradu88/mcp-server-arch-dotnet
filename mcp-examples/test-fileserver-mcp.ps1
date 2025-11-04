# Test script for FileServer MCP integration
# This script tests all FileServer MCP methods

param(
    [string]$BaseUrl = "http://localhost:5000"
)

Write-Host "FileServer MCP Test Script" -ForegroundColor Green
Write-Host "=========================" -ForegroundColor Green
Write-Host "Base URL: $BaseUrl" -ForegroundColor Cyan
Write-Host ""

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

$apiUrl = "$BaseUrl/api/mcp/json"

# Test 1: List Files
Write-Host "1. Listing files..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "1"
        method = "filesystem/list_files"
        params = @{
            directory = ""
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 2: Write File
Write-Host "2. Writing file..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "2"
        method = "filesystem/write_file"
        params = @{
            path = "test.txt"
            content = "Hello from MCP FileServer!`nThis is a test file created at $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 3: Read File
Write-Host "3. Reading file..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "3"
        method = "filesystem/read_file"
        params = @{
            path = "test.txt"
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 4: Get File Info
Write-Host "4. Getting file info..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "4"
        method = "filesystem/get_file_info"
        params = @{
            path = "test.txt"
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 5: Create Directory
Write-Host "5. Creating directory..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "5"
        method = "filesystem/create_directory"
        params = @{
            path = "test-folder"
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""

# Test 6: List Files in Directory
Write-Host "6. Listing files in directory..." -ForegroundColor Yellow
try {
    $request = @{
        jsonrpc = "2.0"
        id = "6"
        method = "filesystem/list_files"
        params = @{
            directory = "test-folder"
        }
    } | ConvertTo-Json -Depth 10

    $response = Invoke-RestMethod -Uri $apiUrl `
        -Method Post `
        -Body $request `
        -ContentType "application/json" `
        -SkipCertificateCheck
    
    Write-Host "   ✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "   ✗ Error: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Test completed!" -ForegroundColor Green


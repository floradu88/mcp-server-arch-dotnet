# Troubleshooting Guide

## Swagger "Failed to fetch" Error

If you're seeing a "Failed to fetch" error when accessing Swagger, try these solutions:

### Solution 1: Use HTTP instead of HTTPS

The issue is often related to self-signed SSL certificates. Try accessing Swagger via HTTP:

- **HTTP**: `http://localhost:5000/swagger`
- **HTTPS**: `https://localhost:5001/swagger` (may require certificate trust)

### Solution 2: Trust the Development Certificate

**Windows (PowerShell as Administrator):**
```powershell
dotnet dev-certs https --trust
```

**Linux/Mac:**
```bash
dotnet dev-certs https --trust
```

After running this command, restart the API server.

### Solution 3: Check if the Server is Running

Ensure the API server is running:

```powershell
# Check if port 5000 or 5001 is in use
netstat -ano | findstr :5000
netstat -ano | findstr :5001
```

### Solution 4: Access Swagger JSON Directly

Test if Swagger JSON is accessible:

- HTTP: `http://localhost:5000/swagger/v1/swagger.json`
- HTTPS: `https://localhost:5001/swagger/v1/swagger.json`

If this works, the issue is with the Swagger UI, not the API.

### Solution 5: Clear Browser Cache

Sometimes browsers cache failed requests. Clear your browser cache or try:
- Incognito/Private mode
- Different browser
- Hard refresh (Ctrl+F5 or Cmd+Shift+R)

### Solution 6: Check Firewall/Antivirus

Firewall or antivirus software may be blocking the connection. Temporarily disable to test.

### Solution 7: Verify Port Configuration

Check `launchSettings.json` to ensure the correct ports are configured:

```json
{
  "applicationUrl": "https://localhost:5001;http://localhost:5000"
}
```

### Solution 8: Check Server Logs

Look at the console output when starting the server. It should show:
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
```

## Common Issues

### Port Already in Use

If you get a port conflict error:

```powershell
# Find process using port 5000
netstat -ano | findstr :5000

# Kill the process (replace PID with actual process ID)
taskkill /PID <PID> /F
```

Or change the port in `launchSettings.json` or use:
```powershell
.\start.ps1 -Port 5002
```

### Build Errors

If the project won't build:

```powershell
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Missing NuGet Packages

If packages are missing:

```powershell
.\scripts\Add-Packages.ps1
```

Or manually:
```powershell
dotnet restore
```

## Getting Help

1. Check the server console output for error messages
2. Verify all prerequisites are installed (.NET 8.0 SDK)
3. Ensure you're in the project root directory when running scripts
4. Check the README.md for setup instructions


# cURL Examples for Testing MCP API

## Prerequisites

- Server running on `https://localhost:5001`
- cURL installed on your system

## Skip SSL Certificate Validation (Development Only)

For development with self-signed certificates, use the `-k` flag or set:
```bash
export CURL_CA_BUNDLE=""
```

Or use `-k` flag in each command (shown in examples below).

## 1. Get All Resources

```bash
curl -k -X GET "https://localhost:5001/api/mcp/resources" \
  -H "accept: application/json" \
  -H "Content-Type: application/json"
```

## 2. Get Specific Resource

```bash
curl -k -X GET "https://localhost:5001/api/mcp/resources/resource-1" \
  -H "accept: application/json" \
  -H "Content-Type: application/json"
```

## 3. Register New Resource

```bash
curl -k -X POST "https://localhost:5001/api/mcp/resources" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My Test Resource",
    "type": "test",
    "uri": "test://my-resource",
    "description": "A test resource for MCP",
    "properties": {
      "key1": "value1",
      "key2": "value2"
    }
  }'
```

## 4. Process MCP Request

```bash
curl -k -X POST "https://localhost:5001/api/mcp/request" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "method": "process",
    "parameters": {
      "query": "What is the weather?",
      "context": "User is asking about weather information"
    }
  }'
```

## 5. Process MCP Message

```bash
curl -k -X POST "https://localhost:5001/api/mcp/message" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "type": "query",
    "content": "Hello, I need help with a task",
    "source": "test-client",
    "destination": "agentic-ai",
    "metadata": {
      "priority": "high",
      "category": "general"
    }
  }'
```

## 6. Pretty Print JSON Response

Add `| jq` to format JSON output (requires jq installed):

```bash
curl -k -X GET "https://localhost:5001/api/mcp/resources" | jq
```

Or use Python:

```bash
curl -k -X GET "https://localhost:5001/api/mcp/resources" | python -m json.tool
```

## 7. Save Response to File

```bash
curl -k -X GET "https://localhost:5001/api/mcp/resources" \
  -H "accept: application/json" \
  -o response.json
```

## 8. Verbose Output (Debugging)

```bash
curl -k -v -X POST "https://localhost:5001/api/mcp/request" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "method": "test",
    "parameters": {}
  }'
```

## Windows PowerShell Alternative

If using PowerShell on Windows, you can use `Invoke-RestMethod`:

```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/mcp/resources" `
  -Method Get `
  -ContentType "application/json" `
  -SkipCertificateCheck
```


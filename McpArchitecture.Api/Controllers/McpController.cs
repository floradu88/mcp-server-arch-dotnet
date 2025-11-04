using McpArchitecture.Domain.Interfaces;
using McpArchitecture.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace McpArchitecture.Api.Controllers;

/// <summary>
/// Controller for MCP (Model Context Protocol) operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class McpController : ControllerBase
{
    private readonly IAgenticAiService _agenticAiService;
    private readonly IMcpResourceProvider _resourceProvider;
    private readonly ILogger<McpController> _logger;

    public McpController(
        IAgenticAiService agenticAiService,
        IMcpResourceProvider resourceProvider,
        ILogger<McpController> logger)
    {
        _agenticAiService = agenticAiService ?? throw new ArgumentNullException(nameof(agenticAiService));
        _resourceProvider = resourceProvider ?? throw new ArgumentNullException(nameof(resourceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Process an MCP request
    /// </summary>
    [HttpPost("request")]
    [ProducesResponseType(typeof(McpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<McpResponse>> ProcessRequest([FromBody] McpRequest request)
    {
        _logger.LogInformation("Received MCP request: {RequestId}, Method: {Method}", request.Id, request.Method);

        if (string.IsNullOrWhiteSpace(request.Method))
        {
            return BadRequest("Method is required");
        }

        var response = await _agenticAiService.ProcessRequestAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Process an MCP message
    /// </summary>
    [HttpPost("message")]
    [ProducesResponseType(typeof(McpMessage), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<McpMessage>> ProcessMessage([FromBody] McpMessage message)
    {
        _logger.LogInformation("Received MCP message: {MessageId}, Type: {Type}", message.Id, message.Type);

        if (string.IsNullOrWhiteSpace(message.Type))
        {
            return BadRequest("Type is required");
        }

        var response = await _agenticAiService.ProcessMessageAsync(message);
        return Ok(response);
    }

    /// <summary>
    /// Get all available resources
    /// </summary>
    [HttpGet("resources")]
    [ProducesResponseType(typeof(IEnumerable<McpResource>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<McpResource>>> GetResources()
    {
        _logger.LogInformation("Getting all resources");

        var resources = await _resourceProvider.GetAllResourcesAsync();
        return Ok(resources);
    }

    /// <summary>
    /// Get a specific resource by ID
    /// </summary>
    [HttpGet("resources/{resourceId}")]
    [ProducesResponseType(typeof(McpResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<McpResource>> GetResource(string resourceId)
    {
        _logger.LogInformation("Getting resource: {ResourceId}", resourceId);

        var resource = await _resourceProvider.GetResourceAsync(resourceId);

        if (resource == null)
        {
            return NotFound($"Resource with ID {resourceId} not found");
        }

        return Ok(resource);
    }

    /// <summary>
    /// Register a new resource
    /// </summary>
    [HttpPost("resources")]
    [ProducesResponseType(typeof(McpResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<McpResource>> RegisterResource([FromBody] McpResource resource)
    {
        _logger.LogInformation("Registering resource: {ResourceId}, Name: {Name}", resource.Id, resource.Name);

        if (string.IsNullOrWhiteSpace(resource.Name))
        {
            return BadRequest("Resource name is required");
        }

        var registeredResource = await _resourceProvider.RegisterResourceAsync(resource);
        return CreatedAtAction(nameof(GetResource), new { resourceId = registeredResource.Id }, registeredResource);
    }
}


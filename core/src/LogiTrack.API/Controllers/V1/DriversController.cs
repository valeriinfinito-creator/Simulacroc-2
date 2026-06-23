using System.Security.Claims;
using LogiTrack.Application.DTOs.Drivers;
using LogiTrack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "OperatorOrAdmin")]
public class DriversController : ControllerBase
{
    private readonly IDriverService _driverService;
    private readonly IAuditService _auditService;

    public DriversController(IDriverService driverService, IAuditService auditService)
    {
        _driverService = driverService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var drivers = await _driverService.GetAllAsync();
        return Ok(drivers);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var driver = await _driverService.GetByIdAsync(id);
        return Ok(driver);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDriverDto dto)
    {
        var driver = await _driverService.CreateAsync(dto);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "CreateDriver", "Driver",
            driver.Id.ToString(), null, driver,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return CreatedAtAction(nameof(GetById), new { id = driver.Id }, driver);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateDriverDto dto)
    {
        var driver = await _driverService.UpdateAsync(id, dto);
        return Ok(driver);
    }

    [HttpPatch("{id:guid}/toggle-active")]
    public async Task<IActionResult> ToggleActive(Guid id)
    {
        await _driverService.ToggleActiveAsync(id);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "ToggleDriverActive", "Driver",
            id.ToString(), null, null,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return NoContent();
    }

    [HttpGet("{id:guid}/availability")]
    public async Task<IActionResult> CheckAvailability(Guid id,
        [FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var available = await _driverService.IsAvailableAsync(id, start, end);
        return Ok(new { available });
    }
}
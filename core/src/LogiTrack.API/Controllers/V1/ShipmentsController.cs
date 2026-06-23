using System.Security.Claims;
using LogiTrack.Application.DTOs.Shipments;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _shipmentService;
    private readonly IAuditService _auditService;

    public ShipmentsController(IShipmentService shipmentService, IAuditService auditService)
    {
        _shipmentService = shipmentService;
        _auditService = auditService;
    }

    [HttpGet]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> GetAll()
    {
        var shipments = await _shipmentService.GetAllAsync();
        return Ok(shipments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var shipment = await _shipmentService.GetByIdAsync(id);
        return Ok(shipment);
    }

    [HttpGet("tracking/{trackingNumber}")]
    public async Task<IActionResult> GetByTracking(string trackingNumber)
    {
        var shipment = await _shipmentService.GetByTrackingNumberAsync(trackingNumber);
        return Ok(shipment);
    }

    [HttpGet("my-shipments")]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> GetMyShipments()
    {
        var clientId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var shipments = await _shipmentService.GetByClientAsync(clientId);
        return Ok(shipments);
    }

    [HttpPost]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Create([FromBody] CreateShipmentDto dto)
    {
        var clientId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var shipment = await _shipmentService.CreateAsync(dto, clientId);

        await _auditService.LogAsync(clientId, "CreateShipment", "Shipment",
            shipment.Id.ToString(), null, shipment,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return CreatedAtAction(nameof(GetById), new { id = shipment.Id }, shipment);
    }

    [HttpPut("{id:guid}/assign")]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignDriverDto dto)
    {
        var shipment = await _shipmentService.AssignDriverAsync(id, dto.DriverId, dto.VehicleId);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "AssignDriver", "Shipment",
            id.ToString(), null, new { dto.DriverId, dto.VehicleId },
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return Ok(shipment);
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        var shipment = await _shipmentService.UpdateStatusAsync(id, dto.Status);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "UpdateStatus", "Shipment",
            id.ToString(), null, new { dto.Status },
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return Ok(shipment);
    }
}

public record AssignDriverDto(Guid DriverId, Guid VehicleId);
public record UpdateStatusDto(ShipmentStatus Status);
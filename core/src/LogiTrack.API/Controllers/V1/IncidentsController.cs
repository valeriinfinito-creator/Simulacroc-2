using System.Security.Claims;
using LogiTrack.Domain.Entities;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class IncidentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public IncidentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> GetAll()
    {
        var incidents = await _context.Incidents
            .Include(i => i.Shipment)
            .Include(i => i.ReportedByUser)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
        return Ok(incidents);
    }

    [HttpPost]
    [Authorize(Policy = "DriverOnly")]
    public async Task<IActionResult> Report([FromBody] ReportIncidentDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var incident = new Incident
        {
            ShipmentId = dto.ShipmentId,
            Type = dto.Type,
            Description = dto.Description,
            ReportedByUserId = userId
        };

        _context.Incidents.Add(incident);

        var shipment = await _context.Shipments.FindAsync(dto.ShipmentId);
        if (shipment != null)
            shipment.Status = ShipmentStatus.Failed;

        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = incident.Id }, incident);
    }

    [HttpPatch("{id:guid}/resolve")]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> Resolve(Guid id)
    {
        var incident = await _context.Incidents.FindAsync(id)
            ?? throw new KeyNotFoundException("Incidencia no encontrada");

        incident.IsResolved = true;
        incident.ResolvedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Ok(incident);
    }
}

public record ReportIncidentDto(Guid ShipmentId, IncidentType Type, string Description);
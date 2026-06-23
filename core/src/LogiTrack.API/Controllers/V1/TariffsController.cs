using System.Security.Claims;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Entities;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class TariffsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public TariffsController(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
        return Ok(tariffs);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTariffDto dto)
    {
        var tariff = new Tariff
        {
            Name = dto.Name,
            PricePerKm = dto.PricePerKm,
            PricePerKg = dto.PricePerKg,
            PriorityCharge = dto.PriorityCharge,
            ApplicablePriority = dto.ApplicablePriority
        };

        _context.Tariffs.Add(tariff);
        await _context.SaveChangesAsync();

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "CreateTariff", "Tariff",
            tariff.Id.ToString(), null, tariff,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return CreatedAtAction(nameof(GetAll), new { id = tariff.Id }, tariff);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateTariffDto dto)
    {
        var tariff = await _context.Tariffs.FindAsync(id)
            ?? throw new KeyNotFoundException("Tarifa no encontrada");

        var old = new { tariff.PricePerKm, tariff.PricePerKg };

        tariff.Name = dto.Name;
        tariff.PricePerKm = dto.PricePerKm;
        tariff.PricePerKg = dto.PricePerKg;
        tariff.PriorityCharge = dto.PriorityCharge;
        tariff.ApplicablePriority = dto.ApplicablePriority;

        await _context.SaveChangesAsync();

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _auditService.LogAsync(userId, "UpdateTariff", "Tariff",
            id.ToString(), old, dto,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return Ok(tariff);
    }
}

public record CreateTariffDto(
    string Name,
    decimal PricePerKm,
    decimal PricePerKg,
    decimal? PriorityCharge,
    Priority? ApplicablePriority);
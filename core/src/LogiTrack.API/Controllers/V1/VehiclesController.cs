using LogiTrack.Domain.Entities;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "OperatorOrAdmin")]
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;

    public VehiclesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _context.Vehicles
            .Include(v => v.Driver).ThenInclude(d => d!.User)
            .Where(v => v.IsActive)
            .ToListAsync();
        return Ok(vehicles);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            Plate = dto.Plate,
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            MaxCapacityKg = dto.MaxCapacityKg,
            DriverId = dto.DriverId
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = vehicle.Id }, vehicle);
    }

    [HttpPut("{id:guid}/maintenance")]
    public async Task<IActionResult> SetMaintenance(Guid id, [FromBody] MaintenanceDto dto)
    {
        var vehicle = await _context.Vehicles.FindAsync(id)
            ?? throw new KeyNotFoundException("Vehículo no encontrado");

        vehicle.NextMaintenanceDate = dto.NextMaintenanceDate;
        await _context.SaveChangesAsync();
        return Ok(vehicle);
    }
}

public record CreateVehicleDto(
    string Plate, string Brand, string Model,
    int Year, double MaxCapacityKg, Guid? DriverId);

public record MaintenanceDto(DateTime NextMaintenanceDate);
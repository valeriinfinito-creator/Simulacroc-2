using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class RoutesController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoutesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var route = await _context.Routes.FindAsync(id)
            ?? throw new KeyNotFoundException("Ruta no encontrada");
        return Ok(route);
    }

    [HttpPut("{id:guid}/recalculate")]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> Recalculate(Guid id, [FromBody] RecalculateRouteDto dto)
    {
        var route = await _context.Routes
            .Include(r => r.Shipments)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new KeyNotFoundException("Ruta no encontrada");

        // Actualizar destino si cambió
        if (!string.IsNullOrEmpty(dto.NewDestinationAddress))
        {
            route.DestinationAddress = dto.NewDestinationAddress;
            route.DestinationLatitude = dto.NewDestinationLatitude;
            route.DestinationLongitude = dto.NewDestinationLongitude;
        }

        // Recalcular distancia
        route.EstimatedDistanceKm = CalculateDistance(
            route.OriginLatitude, route.OriginLongitude,
            route.DestinationLatitude, route.DestinationLongitude);

        // Recalcular tiempo estimado (60 km/h promedio)
        route.EstimatedDurationMinutes = (int)(route.EstimatedDistanceKm / 60 * 60);
        route.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(route);
    }

    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}

public record RecalculateRouteDto(
    string? NewDestinationAddress,
    double NewDestinationLatitude,
    double NewDestinationLongitude,
    string? Reason);
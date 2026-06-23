using LogiTrack.Application.DTOs.Shipments;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Entities;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Infrastructure.Services;

public class ShipmentService : IShipmentService
{
    private readonly AppDbContext _context;
    private readonly IOutboxService _outbox;

    public ShipmentService(AppDbContext context, IOutboxService outbox)
    {
        _context = context;
        _outbox = outbox;
    }

    public async Task<ShipmentDto> CreateAsync(CreateShipmentDto dto, Guid clientId)
    {
        var route = new Route
        {
            OriginAddress = dto.OriginAddress,
            OriginLatitude = dto.OriginLatitude,
            OriginLongitude = dto.OriginLongitude,
            DestinationAddress = dto.DestinationAddress,
            DestinationLatitude = dto.DestinationLatitude,
            DestinationLongitude = dto.DestinationLongitude,
            EstimatedDistanceKm = CalculateDistance(
                dto.OriginLatitude, dto.OriginLongitude,
                dto.DestinationLatitude, dto.DestinationLongitude),
            EstimatedDurationMinutes = 60
        };

        _context.Routes.Add(route);

        var tariff = await _context.Tariffs
            .Where(t => t.IsActive)
            .FirstOrDefaultAsync();

        var cost = tariff != null
            ? (tariff.PricePerKm * (decimal)route.EstimatedDistanceKm) +
              (tariff.PricePerKg * (decimal)dto.WeightKg)
            : 0;

        var shipment = new Shipment
        {
            TrackingNumber = GenerateTrackingNumber(),
            ClientId = clientId,
            RouteId = route.Id,
            Route = route,
            MerchandiseType = dto.MerchandiseType,
            WeightKg = dto.WeightKg,
            Observations = dto.Observations,
            Priority = dto.Priority,
            EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
            Cost = cost,
            Status = ShipmentStatus.Pending
        };

        _context.Shipments.Add(shipment);

        // Outbox pattern: guardar evento en misma transacción
        await _context.SaveChangesAsync();

        await _outbox.PublishAsync("ShipmentCreated", new
        {
            shipment.Id,
            shipment.TrackingNumber,
            shipment.ClientId,
            shipment.Status
        }, shipment.Id);

        return await GetByIdAsync(shipment.Id);
    }

    public async Task<ShipmentDto> GetByIdAsync(Guid id)
    {
        var shipment = await _context.Shipments
            .Include(s => s.Client)
            .Include(s => s.Driver).ThenInclude(d => d!.User)
            .Include(s => s.Route)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new KeyNotFoundException("Envío no encontrado");

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto> GetByTrackingNumberAsync(string trackingNumber)
    {
        var shipment = await _context.Shipments
            .Include(s => s.Client)
            .Include(s => s.Driver).ThenInclude(d => d!.User)
            .Include(s => s.Route)
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber)
            ?? throw new KeyNotFoundException("Envío no encontrado");

        return MapToDto(shipment);
    }

    public async Task<List<ShipmentDto>> GetByClientAsync(Guid clientId)
    {
        var shipments = await _context.Shipments
            .Include(s => s.Client)
            .Include(s => s.Driver).ThenInclude(d => d!.User)
            .Include(s => s.Route)
            .Where(s => s.ClientId == clientId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return shipments.Select(MapToDto).ToList();
    }

    public async Task<List<ShipmentDto>> GetAllAsync()
    {
        var shipments = await _context.Shipments
            .Include(s => s.Client)
            .Include(s => s.Driver).ThenInclude(d => d!.User)
            .Include(s => s.Route)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return shipments.Select(MapToDto).ToList();
    }

    public async Task<ShipmentDto> AssignDriverAsync(Guid shipmentId, Guid driverId, Guid vehicleId)
    {
        var shipment = await _context.Shipments
            .Include(s => s.Route)
            .FirstOrDefaultAsync(s => s.Id == shipmentId)
            ?? throw new KeyNotFoundException("Envío no encontrado");

        var driver = await _context.Drivers
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == driverId)
            ?? throw new KeyNotFoundException("Conductor no encontrado");

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == vehicleId)
            ?? throw new KeyNotFoundException("Vehículo no encontrado");

        // Validar disponibilidad
        var start = DateTime.UtcNow;
        var end = shipment.EstimatedDeliveryDate ?? DateTime.UtcNow.AddDays(1);
        var hasConflict = await _context.Shipments
            .AnyAsync(s =>
                s.DriverId == driverId &&
                s.Id != shipmentId &&
                s.Status != ShipmentStatus.Delivered &&
                s.Status != ShipmentStatus.Cancelled &&
                s.EstimatedDeliveryDate.HasValue &&
                s.CreatedAt < end &&
                s.EstimatedDeliveryDate > start);

        if (hasConflict)
            throw new InvalidOperationException("El conductor tiene un envío activo en ese horario");

        // Validar capacidad del vehículo
        if (vehicle.MaxCapacityKg < shipment.WeightKg)
            throw new InvalidOperationException("El vehículo no tiene capacidad suficiente");

        shipment.DriverId = driverId;
        shipment.VehicleId = vehicleId;
        shipment.Status = ShipmentStatus.Assigned;

        await _context.SaveChangesAsync();

        await _outbox.PublishAsync("ShipmentAssigned", new
        {
            shipment.Id,
            shipment.TrackingNumber,
            DriverName = driver.User.FullName,
            shipment.ClientId
        }, shipment.Id);

        return await GetByIdAsync(shipment.Id);
    }

    public async Task<ShipmentDto> UpdateStatusAsync(Guid shipmentId, ShipmentStatus status)
    {
        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(s => s.Id == shipmentId)
            ?? throw new KeyNotFoundException("Envío no encontrado");

        shipment.Status = status;

        if (status == ShipmentStatus.Delivered)
            shipment.ActualDeliveryDate = DateTime.UtcNow;

        var evt = new ShipmentEvent
        {
            ShipmentId = shipmentId,
            Status = status,
            Description = $"Estado actualizado a {status}"
        };

        _context.ShipmentEvents.Add(evt);
        await _context.SaveChangesAsync();

        await _outbox.PublishAsync("ShipmentStatusUpdated", new
        {
            shipment.Id,
            shipment.TrackingNumber,
            Status = status.ToString(),
            shipment.ClientId
        }, shipment.Id);

        return await GetByIdAsync(shipment.Id);
    }

    private static string GenerateTrackingNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var random = Random.Shared.Next(1000, 9999);
        return $"LT-{timestamp}-{random}";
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

    private static ShipmentDto MapToDto(Shipment s) => new()
    {
        Id = s.Id,
        TrackingNumber = s.TrackingNumber,
        Status = s.Status,
        Priority = s.Priority,
        MerchandiseType = s.MerchandiseType,
        WeightKg = s.WeightKg,
        Cost = s.Cost,
        EstimatedDeliveryDate = s.EstimatedDeliveryDate,
        ActualDeliveryDate = s.ActualDeliveryDate,
        Observations = s.Observations,
        ClientName = s.Client?.FullName ?? "",
        DriverName = s.Driver?.User?.FullName,
        OriginAddress = s.Route?.OriginAddress ?? "",
        DestinationAddress = s.Route?.DestinationAddress ?? "",
        CreatedAt = s.CreatedAt
    };
}
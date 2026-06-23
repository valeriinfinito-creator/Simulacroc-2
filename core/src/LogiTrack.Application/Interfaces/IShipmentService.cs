using LogiTrack.Application.DTOs.Shipments;
using LogiTrack.Domain.Enums;

namespace LogiTrack.Application.Interfaces;

public interface IShipmentService
{
    Task<ShipmentDto> CreateAsync(CreateShipmentDto dto, Guid clientId);
    Task<ShipmentDto> GetByIdAsync(Guid id);
    Task<ShipmentDto> GetByTrackingNumberAsync(string trackingNumber);
    Task<List<ShipmentDto>> GetByClientAsync(Guid clientId);
    Task<List<ShipmentDto>> GetAllAsync();
    Task<ShipmentDto> AssignDriverAsync(Guid shipmentId, Guid driverId, Guid vehicleId);
    Task<ShipmentDto> UpdateStatusAsync(Guid shipmentId, ShipmentStatus status);
}
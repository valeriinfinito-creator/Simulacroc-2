using LogiTrack.Domain.Enums;

namespace LogiTrack.Application.DTOs.Shipments;

public class ShipmentDto
{
    public Guid Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public Priority Priority { get; set; }
    public string MerchandiseType { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public decimal Cost { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public string? Observations { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string OriginAddress { get; set; } = string.Empty;
    public string DestinationAddress { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
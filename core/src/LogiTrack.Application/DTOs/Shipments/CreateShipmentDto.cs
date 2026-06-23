using LogiTrack.Domain.Enums;

namespace LogiTrack.Application.DTOs.Shipments;

public class CreateShipmentDto
{
    public string OriginAddress { get; set; } = string.Empty;
    public double OriginLatitude { get; set; }
    public double OriginLongitude { get; set; }
    public string DestinationAddress { get; set; } = string.Empty;
    public double DestinationLatitude { get; set; }
    public double DestinationLongitude { get; set; }
    public string MerchandiseType { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public string? Observations { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? EstimatedDeliveryDate { get; set; }
}
using LogiTrack.Domain.Common;

namespace LogiTrack.Domain.Entities;

public class Route : BaseEntity
{
    public string OriginAddress { get; set; } = string.Empty;
    public double OriginLatitude { get; set; }
    public double OriginLongitude { get; set; }

    public string DestinationAddress { get; set; } = string.Empty;
    public double DestinationLatitude { get; set; }
    public double DestinationLongitude { get; set; }

    public double EstimatedDistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
using LogiTrack.Domain.Common;
using LogiTrack.Domain.Enums;

namespace LogiTrack.Domain.Entities;

public class Shipment : BaseEntity
{
    public string TrackingNumber { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
    public Priority Priority { get; set; } = Priority.Medium;

    public string MerchandiseType { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public string? Observations { get; set; }

    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }

    public decimal Cost { get; set; }

    // Relaciones
    public Guid ClientId { get; set; }
    public User Client { get; set; } = null!;

    public Guid? DriverId { get; set; }
    public Driver? Driver { get; set; }

    public Guid? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public Guid RouteId { get; set; }
    public Route Route { get; set; } = null!;

    public DeliveryEvidence? Evidence { get; set; }
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    public ICollection<ShipmentEvent> Events { get; set; } = new List<ShipmentEvent>();
    public ICollection<OutboxMessage> OutboxMessages { get; set; } = new List<OutboxMessage>();
}
using LogiTrack.Domain.Common;

namespace LogiTrack.Domain.Entities;

public class OutboxMessage : BaseEntity
{
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public bool IsProcessed { get; set; } = false;
    public DateTime? ProcessedAt { get; set; }
    public int RetryCount { get; set; } = 0;
    public string? Error { get; set; }

    public Guid? ShipmentId { get; set; }
    public Shipment? Shipment { get; set; }
}
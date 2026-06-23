using LogiTrack.Domain.Common;
using LogiTrack.Domain.Enums;

namespace LogiTrack.Domain.Entities;

public class DeliveryEvidence : BaseEntity
{
    public Guid ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public string PhotoUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CapturedAt { get; set; }

    // Datos extraídos por IA
    public string? ReceiverName { get; set; }
    public string? ReceiverIdNumber { get; set; }
    public string? GuideNumber { get; set; }
    public ValidationResult ValidationResult { get; set; } = ValidationResult.PendingReview;
    public string? ValidationNotes { get; set; }

    public Guid CapturedByUserId { get; set; }
    public User CapturedByUser { get; set; } = null!;
}
using LogiTrack.Domain.Common;

namespace LogiTrack.Domain.Entities;

public class Driver : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string LicenseNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
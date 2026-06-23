using LogiTrack.Domain.Common;

namespace LogiTrack.Domain.Entities;

public class Vehicle : BaseEntity
{
    public string Plate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public double MaxCapacityKg { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? NextMaintenanceDate { get; set; }

    public Guid? DriverId { get; set; }
    public Driver? Driver { get; set; }

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
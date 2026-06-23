using LogiTrack.Domain.Common;
using LogiTrack.Domain.Enums;

namespace LogiTrack.Domain.Entities;

public class Tariff : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal PricePerKm { get; set; }
    public decimal PricePerKg { get; set; }
    public decimal? PriorityCharge { get; set; }
    public Priority? ApplicablePriority { get; set; }
    public bool IsActive { get; set; } = true;
}
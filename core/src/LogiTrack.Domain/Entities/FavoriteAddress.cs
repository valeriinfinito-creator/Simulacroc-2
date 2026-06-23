using LogiTrack.Domain.Common;

namespace LogiTrack.Domain.Entities;

public class FavoriteAddress : BaseEntity
{
    public Guid ClientId { get; set; }
    public User Client { get; set; } = null!;

    public string Label { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? RecipientPhone { get; set; }
}
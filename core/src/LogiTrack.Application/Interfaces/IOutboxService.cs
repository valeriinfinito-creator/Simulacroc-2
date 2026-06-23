namespace LogiTrack.Application.Interfaces;

public interface IOutboxService
{
    Task PublishAsync(string eventType, object payload, Guid? shipmentId = null);
    Task ProcessPendingAsync();
}
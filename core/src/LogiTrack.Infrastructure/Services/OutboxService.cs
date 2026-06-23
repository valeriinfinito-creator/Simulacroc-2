using System.Text.Json;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Entities;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LogiTrack.Infrastructure.Services;

public class OutboxService : IOutboxService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OutboxService> _logger;

    public OutboxService(AppDbContext context, ILogger<OutboxService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task PublishAsync(string eventType, object payload, Guid? shipmentId = null)
    {
        var message = new OutboxMessage
        {
            EventType = eventType,
            Payload = JsonSerializer.Serialize(payload),
            ShipmentId = shipmentId
        };

        _context.OutboxMessages.Add(message);
        await _context.SaveChangesAsync();
    }

    public async Task ProcessPendingAsync()
    {
        var pending = await _context.OutboxMessages
            .Where(m => !m.IsProcessed && m.RetryCount < 3)
            .OrderBy(m => m.CreatedAt)
            .Take(20)
            .ToListAsync();

        foreach (var message in pending)
        {
            try
            {
                // El notification-service procesa estos mensajes via polling
                message.IsProcessed = true;
                message.ProcessedAt = DateTime.UtcNow;
                _logger.LogInformation("Outbox message {Id} of type {Type} marked as processed",
                    message.Id, message.EventType);
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;
                _logger.LogError(ex, "Error processing outbox message {Id}", message.Id);
            }
        }

        await _context.SaveChangesAsync();
    }
}
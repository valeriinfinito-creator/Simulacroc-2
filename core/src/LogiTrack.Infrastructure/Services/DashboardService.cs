using LogiTrack.Application.DTOs.Dashboard;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OperationalDashboardDto> GetOperationalAsync()
    {
        var shipments = await _context.Shipments
            .Include(s => s.Driver).ThenInclude(d => d!.User)
            .ToListAsync();

        var incidents = await _context.Incidents.CountAsync();

        var delivered = shipments.Where(s => s.Status == ShipmentStatus.Delivered).ToList();
        var avgTime = delivered.Any()
            ? delivered
                .Where(s => s.ActualDeliveryDate.HasValue)
                .Average(s => (s.ActualDeliveryDate!.Value - s.CreatedAt).TotalMinutes)
            : 0;

        var topDrivers = shipments
            .Where(s => s.Driver != null)
            .GroupBy(s => new { s.DriverId, s.Driver!.User.FullName })
            .Select(g => new DriverPerformanceDto
            {
                DriverName = g.Key.FullName,
                DeliveriesCompleted = g.Count(s => s.Status == ShipmentStatus.Delivered),
                AverageTimeMinutes = g
                    .Where(s => s.ActualDeliveryDate.HasValue)
                    .Select(s => (s.ActualDeliveryDate!.Value - s.CreatedAt).TotalMinutes)
                    .DefaultIfEmpty(0)
                    .Average()
            })
            .OrderByDescending(d => d.DeliveriesCompleted)
            .Take(5)
            .ToList();

        return new OperationalDashboardDto
        {
            TotalDelivered = delivered.Count,
            TotalPending = shipments.Count(s => s.Status == ShipmentStatus.Pending || s.Status == ShipmentStatus.Assigned),
            TotalDelayed = shipments.Count(s =>
                s.EstimatedDeliveryDate.HasValue &&
                s.EstimatedDeliveryDate < DateTime.UtcNow &&
                s.Status != ShipmentStatus.Delivered &&
                s.Status != ShipmentStatus.Cancelled),
            TotalIncidents = incidents,
            AverageDeliveryTimeMinutes = avgTime,
            TopDrivers = topDrivers
        };
    }

    public async Task<FinancialDashboardDto> GetFinancialAsync(DateTime from, DateTime to)
    {
        var shipments = await _context.Shipments
            .Include(s => s.Client)
            .Include(s => s.Route)
            .Where(s => s.CreatedAt >= from && s.CreatedAt <= to && s.Status == ShipmentStatus.Delivered)
            .ToListAsync();

        var revenueByRoute = shipments
            .GroupBy(s => $"{s.Route.OriginAddress} → {s.Route.DestinationAddress}")
            .Select(g => new RouteRevenueDto
            {
                Route = g.Key,
                Revenue = g.Sum(s => s.Cost),
                TotalShipments = g.Count()
            })
            .OrderByDescending(r => r.Revenue)
            .Take(10)
            .ToList();

        var revenueByClient = shipments
            .GroupBy(s => s.Client.FullName)
            .Select(g => new ClientRevenueDto
            {
                ClientName = g.Key,
                Revenue = g.Sum(s => s.Cost),
                TotalShipments = g.Count()
            })
            .OrderByDescending(r => r.Revenue)
            .Take(10)
            .ToList();

        return new FinancialDashboardDto
        {
            TotalRevenue = shipments.Sum(s => s.Cost),
            TotalOperationalCost = shipments.Sum(s => s.Cost) * 0.6m,
            RevenueByRoute = revenueByRoute,
            RevenueByClient = revenueByClient
        };
    }
}
namespace LogiTrack.Application.DTOs.Dashboard;

public class OperationalDashboardDto
{
    public int TotalDelivered { get; set; }
    public int TotalPending { get; set; }
    public int TotalDelayed { get; set; }
    public int TotalIncidents { get; set; }
    public double AverageDeliveryTimeMinutes { get; set; }
    public List<DriverPerformanceDto> TopDrivers { get; set; } = new();
}

public class DriverPerformanceDto
{
    public string DriverName { get; set; } = string.Empty;
    public int DeliveriesCompleted { get; set; }
    public double AverageTimeMinutes { get; set; }
    public int Incidents { get; set; }
}

public class FinancialDashboardDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalOperationalCost { get; set; }
    public decimal NetProfit => TotalRevenue - TotalOperationalCost;
    public List<RouteRevenueDto> RevenueByRoute { get; set; } = new();
    public List<ClientRevenueDto> RevenueByClient { get; set; } = new();
}

public class RouteRevenueDto
{
    public string Route { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int TotalShipments { get; set; }
}

public class ClientRevenueDto
{
    public string ClientName { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int TotalShipments { get; set; }
}
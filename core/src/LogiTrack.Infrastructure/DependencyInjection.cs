using LogiTrack.Application.Interfaces;
using LogiTrack.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;

namespace LogiTrack.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddScoped<IDriverService, DriverService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IOutboxService, OutboxService>();

        // MinIO client

        var minioEndpoint = config["Minio__Endpoint"] ?? "minio:9000";
        var minioAccess = config["Minio__AccessKey"] ?? "";
        var minioSecret = config["Minio__SecretKey"] ?? "";

        if (!string.IsNullOrEmpty(minioAccess) && !string.IsNullOrEmpty(minioSecret))
        {
            services.AddMinio(c => c
            .WithEndpoint(minioEndpoint)
            .WithCredentials(minioAccess, minioSecret)
            .WithSSL(false));
        }
        else
        {
    // Registrar cliente vacío para que no rompa el arranque
            services.AddMinio(c => c
            .WithEndpoint(minioEndpoint)
            .WithCredentials("minioadmin", "minioadmin")
            .WithSSL(false));
        }
    }
}
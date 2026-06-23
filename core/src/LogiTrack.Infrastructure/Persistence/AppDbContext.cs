using LogiTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<DeliveryEvidence> DeliveryEvidences => Set<DeliveryEvidence>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ShipmentEvent> ShipmentEvents => Set<ShipmentEvent>();
    public DbSet<FavoriteAddress> FavoriteAddresses => Set<FavoriteAddress>();
    public DbSet<Tariff> Tariffs => Set<Tariff>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Soft delete — EF filtra automáticamente los registros eliminados
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Driver>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Vehicle>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Shipment>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Incident>().HasQueryFilter(e => !e.IsDeleted);

        // Mapeo de relaciones — EF necesita saber cómo hacer los JOINs
        modelBuilder.Entity<Shipment>()
            .HasOne(s => s.Client)
            .WithMany()
            .HasForeignKey(s => s.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Shipment>()
            .HasOne(s => s.Driver)
            .WithMany(d => d.Shipments)
            .HasForeignKey(s => s.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeliveryEvidence>()
            .HasOne(e => e.CapturedByUser)
            .WithMany()
            .HasForeignKey(e => e.CapturedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Incident>()
            .HasOne(i => i.ReportedByUser)
            .WithMany()
            .HasForeignKey(i => i.ReportedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Precisión de decimales
        modelBuilder.Entity<Shipment>()
            .Property(s => s.Cost)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Tariff>()
            .Property(t => t.PricePerKm)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Tariff>()
            .Property(t => t.PricePerKg)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Tariff>()
            .Property(t => t.PriorityCharge)
            .HasPrecision(18, 2);

            // Guardar enums como string en la BD
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<Shipment>()
            .Property(s => s.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Shipment>()
            .Property(s => s.Priority)
            .HasConversion<string>();

        modelBuilder.Entity<Incident>()
            .Property(i => i.Type)
            .HasConversion<string>();

        modelBuilder.Entity<Notification>()
            .Property(n => n.Event)
            .HasConversion<string>();

        modelBuilder.Entity<Notification>()
            .Property(n => n.Type)
            .HasConversion<string>();

        modelBuilder.Entity<DeliveryEvidence>()
            .Property(d => d.ValidationResult)
            .HasConversion<string>();

        modelBuilder.Entity<ShipmentEvent>()
            .Property(s => s.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Tariff>()
            .Property(t => t.ApplicablePriority)
            .HasConversion<string>();

        // Decirle a EF que NO gestione el esquema — las tablas ya existen via init.sql
        modelBuilder.HasDefaultSchema(null);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is Domain.Common.BaseEntity entity)
            {
                if (entry.State == EntityState.Modified)
                    entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
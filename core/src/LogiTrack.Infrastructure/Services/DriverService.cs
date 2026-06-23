using LogiTrack.Application.DTOs.Drivers;
using LogiTrack.Application.Interfaces;
using LogiTrack.Domain.Entities;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Infrastructure.Services;

public class DriverService : IDriverService
{
    private readonly AppDbContext _context;

    public DriverService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DriverDto> CreateAsync(CreateDriverDto dto)
    {
        var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
        if (exists) throw new ArgumentException("El email ya está registrado");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Driver
        };

        _context.Users.Add(user);

        var driver = new Driver
        {
            UserId = user.Id,
            User = user,
            LicenseNumber = dto.LicenseNumber,
            Phone = dto.Phone
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return MapToDto(driver);
    }

    public async Task<DriverDto> GetByIdAsync(Guid id)
    {
        var driver = await _context.Drivers
            .Include(d => d.User)
            .Include(d => d.Shipments)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException("Conductor no encontrado");

        return MapToDto(driver);
    }

    public async Task<List<DriverDto>> GetAllAsync()
    {
        var drivers = await _context.Drivers
            .Include(d => d.User)
            .Include(d => d.Shipments)
            .ToListAsync();

        return drivers.Select(MapToDto).ToList();
    }

    public async Task<DriverDto> UpdateAsync(Guid id, CreateDriverDto dto)
    {
        var driver = await _context.Drivers
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException("Conductor no encontrado");

        driver.User.FullName = dto.FullName;
        driver.LicenseNumber = dto.LicenseNumber;
        driver.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return MapToDto(driver);
    }

    public async Task ToggleActiveAsync(Guid id)
    {
        var driver = await _context.Drivers
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new KeyNotFoundException("Conductor no encontrado");

        driver.User.IsActive = !driver.User.IsActive;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsAvailableAsync(Guid driverId, DateTime start, DateTime end)
    {
        // Verifica que no haya envíos activos solapados
        var hasConflict = await _context.Shipments
            .AnyAsync(s =>
                s.DriverId == driverId &&
                s.Status != Domain.Enums.ShipmentStatus.Delivered &&
                s.Status != Domain.Enums.ShipmentStatus.Cancelled &&
                s.EstimatedDeliveryDate.HasValue &&
                s.CreatedAt < end &&
                s.EstimatedDeliveryDate > start);

        return !hasConflict;
    }

    private static DriverDto MapToDto(Driver driver) => new()
    {
        Id = driver.Id,
        FullName = driver.User.FullName,
        Email = driver.User.Email,
        LicenseNumber = driver.LicenseNumber,
        Phone = driver.Phone,
        IsAvailable = driver.IsAvailable,
        IsActive = driver.User.IsActive,
        CurrentLatitude = driver.CurrentLatitude,
        CurrentLongitude = driver.CurrentLongitude,
        TotalDeliveries = driver.Shipments?.Count(s =>
            s.Status == Domain.Enums.ShipmentStatus.Delivered) ?? 0
    };
}
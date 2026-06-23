using LogiTrack.Application.DTOs.Drivers;

namespace LogiTrack.Application.Interfaces;

public interface IDriverService
{
    Task<DriverDto> CreateAsync(CreateDriverDto dto);
    Task<DriverDto> GetByIdAsync(Guid id);
    Task<List<DriverDto>> GetAllAsync();
    Task<DriverDto> UpdateAsync(Guid id, CreateDriverDto dto);
    Task ToggleActiveAsync(Guid id);
    Task<bool> IsAvailableAsync(Guid driverId, DateTime start, DateTime end);
}
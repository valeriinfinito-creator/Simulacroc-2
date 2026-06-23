using System.Security.Claims;
using LogiTrack.Domain.Entities;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class FavoriteAddressesController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoriteAddressesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var favorites = await _context.FavoriteAddresses
            .Where(f => f.ClientId == userId)
            .ToListAsync();
        return Ok(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFavoriteDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var favorite = new FavoriteAddress
        {
            ClientId = userId,
            Label = dto.Label,
            Address = dto.Address,
            RecipientName = dto.RecipientName,
            RecipientPhone = dto.RecipientPhone
        };
        _context.FavoriteAddresses.Add(favorite);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMine), new { id = favorite.Id }, favorite);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var favorite = await _context.FavoriteAddresses
            .FirstOrDefaultAsync(f => f.Id == id && f.ClientId == userId)
            ?? throw new KeyNotFoundException("Dirección no encontrada");

        favorite.IsDeleted = true;
        favorite.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public record CreateFavoriteDto(
    string Label,
    string Address,
    string? RecipientName,
    string? RecipientPhone);
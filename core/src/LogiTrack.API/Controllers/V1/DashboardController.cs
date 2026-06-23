using LogiTrack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("operational")]
    [Authorize(Policy = "OperatorOrAdmin")]
    public async Task<IActionResult> GetOperational()
    {
        var dashboard = await _dashboardService.GetOperationalAsync();
        return Ok(dashboard);
    }

    [HttpGet("financial")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetFinancial(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        var dashboard = await _dashboardService.GetFinancialAsync(from, to);
        return Ok(dashboard);
    }
}
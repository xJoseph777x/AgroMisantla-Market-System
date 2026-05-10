using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardWebController : ControllerBase
{
    private readonly DashboardServiceWeb _service;

    public DashboardWebController(DashboardServiceWeb service)
    {
        _service = service;
    }

    // GET /api/DashboardWeb/stats
    [HttpGet("stats")]
    public async Task<IActionResult> ObtenerStats()
    {
        var stats = await _service.ObtenerStatsAsync();
        return Ok(stats);
    }

    // GET /api/DashboardWeb/agricultores-recientes
    [HttpGet("agricultores-recientes")]
    public async Task<IActionResult> AgricultoresRecientes()
    {
        var lista = await _service.ObtenerAgricultoresRecientesAsync();
        return Ok(lista);
    }

    // GET /api/DashboardWeb/reportes-pendientes
    [HttpGet("reportes-pendientes")]
    public async Task<IActionResult> ReportesPendientes()
    {
        var lista = await _service.ObtenerReportesPendientesAsync();
        return Ok(lista);
    }
}

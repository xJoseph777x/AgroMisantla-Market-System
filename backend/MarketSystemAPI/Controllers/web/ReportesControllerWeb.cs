using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesWebController : ControllerBase
{
    private readonly ReportesServiceWeb _service;

    public ReportesWebController(ReportesServiceWeb service)
    {
        _service = service;
    }

    // GET /api/ReportesWeb?buscar=&estado=
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? buscar, [FromQuery] string? estado)
    {
        var lista = await _service.ListarAsync(buscar, estado);
        return Ok(lista);
    }

    // GET /api/ReportesWeb/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var detalle = await _service.ObtenerPorIdAsync(id);
        if (detalle == null) return NotFound(new { mensaje = "Reporte no encontrado" });
        return Ok(detalle);
    }

    // PATCH /api/ReportesWeb/{id}/estado
    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoReporteWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.NuevoEstado))
            return BadRequest(new { mensaje = "El nuevo estado es obligatorio" });

        var (exito, mensaje) = await _service.CambiarEstadoAsync(id, request.NuevoEstado);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }
}

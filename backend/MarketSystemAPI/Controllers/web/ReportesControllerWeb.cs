using MarketSystemAPI.DTOs.Reportes;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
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

    [HttpPost]
    public async Task<IActionResult> CrearReporte([FromBody] CrearReporteDTO request)
    {
        if (string.IsNullOrWhiteSpace(request.Motivo))
            return BadRequest(new { mensaje = "El motivo del reporte es obligatorio" });

        if (request.IdVendedorReportado <= 0 || request.IdUsuarioReportante <= 0)
            return BadRequest(new { mensaje = "IDs de usuario inválidos" });

        var (exito, mensaje, datos) = await _service.CrearReporteAsync(request);

        if (!exito)
            return BadRequest(new { mensaje });

        return StatusCode(201, new { mensaje, datos });
    }
}

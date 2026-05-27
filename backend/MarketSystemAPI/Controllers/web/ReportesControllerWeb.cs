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

    // ================================================================
    // POST /api/ReportesWeb/cliente
    // Crear reporte de VENDEDOR a CLIENTE
    // ================================================================
    [HttpPost("cliente")]
    public async Task<ActionResult<ReporteCreadoDTO>> CrearReporteCliente([FromBody] CrearReporteClienteDTO request)
    {
        try
        {
            if (request.ClienteId <= 0)  // ← CORREGIDO
                return BadRequest(new { mensaje = "ID de cliente inválido" });

            if (request.ReportadoPorId <= 0)  // ← CORREGIDO
                return BadRequest(new { mensaje = "ID de usuario reportante inválido" });

            if (string.IsNullOrWhiteSpace(request.Motivo))
                return BadRequest(new { mensaje = "El motivo es obligatorio" });

            var (exito, mensaje, datos) = await _service.CrearReporteClienteAsync(request);

            if (!exito)
                return BadRequest(new { mensaje });

            return Ok(new { mensaje, datos });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al crear reporte: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/ReportesWeb/cliente/listar
    // Listar reportes de clientes
    // ================================================================
    [HttpGet("cliente/listar")]
    public async Task<IActionResult> ListarReportesCliente([FromQuery] string? buscar, [FromQuery] string? estado)
    {
        var lista = await _service.ListarReportesClienteAsync(buscar, estado);
        return Ok(lista);
    }

    // ================================================================
    // GET /api/ReportesWeb/cliente/{id}
    // Obtener detalle de reporte de cliente
    // ================================================================
    [HttpGet("cliente/{id}")]
    public async Task<IActionResult> ObtenerReporteClientePorId(int id)
    {
        var detalle = await _service.ObtenerReporteClientePorIdAsync(id);
        if (detalle == null) return NotFound(new { mensaje = "Reporte de cliente no encontrado" });
        return Ok(detalle);
    }

    // ================================================================
    // PATCH /api/ReportesWeb/cliente/{id}/estado
    // Cambiar estado de reporte de cliente
    // ================================================================
    [HttpPatch("cliente/{id}/estado")]
    public async Task<IActionResult> CambiarEstadoReporteCliente(int id, [FromBody] CambiarEstadoReporteWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.NuevoEstado))
            return BadRequest(new { mensaje = "El nuevo estado es obligatorio" });

        var (exito, mensaje) = await _service.CambiarEstadoReporteClienteAsync(id, request.NuevoEstado);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }
}

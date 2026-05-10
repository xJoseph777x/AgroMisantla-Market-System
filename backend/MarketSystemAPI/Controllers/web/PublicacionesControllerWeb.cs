using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PublicacionesWebController : ControllerBase
{
    private readonly PublicacionesServiceWeb _service;

    public PublicacionesWebController(PublicacionesServiceWeb service)
    {
        _service = service;
    }

    // GET /api/PublicacionesWeb?buscar=&estado=&categoria=
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] string? buscar,
        [FromQuery] string? estado,
        [FromQuery] string? categoria)
    {
        var lista = await _service.ListarAsync(buscar, estado, categoria);
        return Ok(lista);
    }

    // GET /api/PublicacionesWeb/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var detalle = await _service.ObtenerPorIdAsync(id);
        if (detalle == null) return NotFound(new { mensaje = "Publicacion no encontrada" });
        return Ok(detalle);
    }

    // PATCH /api/PublicacionesWeb/{id}/estado
    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoPublicacionWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.NuevoEstado))
            return BadRequest(new { mensaje = "El nuevo estado es obligatorio" });

        var (exito, mensaje) = await _service.CambiarEstadoAsync(id, request.NuevoEstado);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }
}

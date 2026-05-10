using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasWebController : ControllerBase
{
    private readonly CategoriasServiceWeb _service;

    public CategoriasWebController(CategoriasServiceWeb service)
    {
        _service = service;
    }

    // GET /api/CategoriasWeb?buscar=
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? buscar)
    {
        var lista = await _service.ListarAsync(buscar);
        return Ok(lista);
    }

    // POST /api/CategoriasWeb
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CategoriaFormWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return BadRequest(new { mensaje = "El nombre de la categoria es obligatorio" });

        var (exito, mensaje) = await _service.CrearAsync(request);
        if (!exito) return Conflict(new { mensaje });
        return StatusCode(201, new { mensaje });
    }

    // PUT /api/CategoriasWeb/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Editar(int id, [FromBody] CategoriaFormWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return BadRequest(new { mensaje = "El nombre de la categoria es obligatorio" });

        var (exito, mensaje) = await _service.EditarAsync(id, request);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }

    // PATCH /api/CategoriasWeb/{id}/estado
    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var (exito, mensaje) = await _service.CambiarEstadoAsync(id);
        if (!exito) return NotFound(new { mensaje });
        return Ok(new { mensaje });
    }

    // DELETE /api/CategoriasWeb/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var (exito, mensaje) = await _service.EliminarAsync(id);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }
}

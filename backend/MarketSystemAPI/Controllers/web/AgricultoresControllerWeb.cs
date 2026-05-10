using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgricultoresWebController : ControllerBase
{
    private readonly AgricultoresServiceWeb _service;

    public AgricultoresWebController(AgricultoresServiceWeb service)
    {
        _service = service;
    }

    // GET /api/AgricultoresWeb?buscar=&estado=
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? buscar, [FromQuery] string? estado)
    {
        var lista = await _service.ListarAsync(buscar, estado);
        return Ok(lista);
    }

    // GET /api/AgricultoresWeb/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var detalle = await _service.ObtenerPorIdAsync(id);
        if (detalle == null) return NotFound(new { mensaje = "Agricultor no encontrado" });
        return Ok(detalle);
    }

    // POST /api/AgricultoresWeb
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] AgricultorCrearWeb request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre) ||
            string.IsNullOrWhiteSpace(request.Apellido) ||
            string.IsNullOrWhiteSpace(request.Correo) ||
            string.IsNullOrWhiteSpace(request.Contrasena) ||
            string.IsNullOrWhiteSpace(request.Telefono) ||
            string.IsNullOrWhiteSpace(request.Municipio))
        {
            return BadRequest(new { mensaje = "Faltan campos obligatorios" });
        }

        var (exito, mensaje) = await _service.CrearAsync(request);
        if (!exito) return Conflict(new { mensaje });

        return StatusCode(201, new { mensaje });
    }

    // PUT /api/AgricultoresWeb/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Editar(int id, [FromBody] AgricultorCrearWeb request)
    {
        var (exito, mensaje) = await _service.EditarAsync(id, request);
        if (!exito) return BadRequest(new { mensaje });
        return Ok(new { mensaje });
    }

    // PATCH /api/AgricultoresWeb/{id}/estado
    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var (exito, mensaje) = await _service.CambiarEstadoAsync(id);
        if (!exito) return NotFound(new { mensaje });
        return Ok(new { mensaje });
    }

    // DELETE /api/AgricultoresWeb/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var (exito, mensaje) = await _service.EliminarAsync(id);
        if (!exito) return NotFound(new { mensaje });
        return Ok(new { mensaje });
    }
}

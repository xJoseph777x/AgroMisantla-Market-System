using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.Extensions;
using MarketSystemAPI.DTOs.Mensajes;
using MarketSystemAPI.Services;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MensajeController : ControllerBase
{
    private readonly MensajeService _service;

    public MensajeController(MensajeService service)
    {
        _service = service;
    }

    // ================================================================
    // POST /api/Mensaje
    // Enviar mensaje a un usuario (vendedor)
    // ================================================================
    [HttpPost]
    public async Task<ActionResult<MensajeMovilDTO>> EnviarMensaje([FromBody] EnviarMensajeRequestDTO request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Contenido))
                return BadRequest(new { mensaje = "El contenido del mensaje no puede estar vacío" });

            if (request.RemitenteId <= 0 || request.DestinatarioId <= 0)
                return BadRequest(new { mensaje = "IDs de usuario inválidos" });

            if (request.RemitenteId != User.GetUserId())
                return Forbid();

            var (exito, mensaje, datos) = await _service.EnviarMensajeAsync(request);

            if (!exito)
                return BadRequest(new { mensaje });

            return StatusCode(201, datos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al enviar mensaje: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Mensaje/{usuarioId}
    // Obtener todas las conversaciones del usuario
    // ================================================================
    [HttpGet("{usuarioId}")]
    public async Task<ActionResult<List<MensajeMovilDTO>>> ObtenerConversaciones(int usuarioId)
    {
        try
        {
            if (usuarioId <= 0)
                return BadRequest(new { mensaje = "ID de usuario inválido" });

            if (usuarioId != User.GetUserId())
                return Forbid();

            var mensajes = await _service.ObtenerConversacionesAsync(usuarioId);

            if (mensajes.Count == 0)
                return NotFound(new { mensaje = "No hay conversaciones para este usuario" });

            return Ok(mensajes);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener conversaciones: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Mensaje/con/{otroUsuarioId}?usuarioId={usuarioId}
    // Obtener mensajes entre dos usuarios específicos
    // ================================================================
    [HttpGet("con/{otroUsuarioId}")]
    public async Task<ActionResult<List<MensajeMovilDTO>>> ObtenerConversacionCon(int otroUsuarioId, [FromQuery] int usuarioId)
    {
        try
        {
            if (usuarioId <= 0 || otroUsuarioId <= 0)
                return BadRequest(new { mensaje = "IDs de usuario inválidos" });

            if (usuarioId == otroUsuarioId)
                return BadRequest(new { mensaje = "No puedes obtener una conversación contigo mismo" });

            if (usuarioId != User.GetUserId())
                return Forbid();

            var mensajes = await _service.ObtenerConversacionConAsync(usuarioId, otroUsuarioId);

            if (mensajes.Count == 0)
                return NotFound(new { mensaje = "No hay mensajes entre estos usuarios" });

            return Ok(mensajes);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener conversación: {ex.Message}" });
        }
    }

    // ================================================================
    // PUT /api/Mensaje/{mensajeId}/leer
    // Marcar un mensaje como leído
    // ================================================================
    [HttpPut("{mensajeId}/leer")]
    public async Task<ActionResult> MarcarComoLeido(int mensajeId)
    {
        try
        {
            if (mensajeId <= 0)
                return BadRequest(new { mensaje = "ID de mensaje inválido" });

            var (exito, mensaje) = await _service.MarcarComoleidoAsync(mensajeId);

            if (!exito)
                return NotFound(new { mensaje });

            return Ok(new { mensaje });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al marcar mensaje como leído: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Mensaje/no-leidos/{usuarioId}
    // Obtener mensajes no leídos del usuario
    // ================================================================
    [HttpGet("no-leidos/{usuarioId}")]
    public async Task<ActionResult<List<MensajeMovilDTO>>> ObtenerNoLeidos(int usuarioId)
    {
        try
        {
            if (usuarioId <= 0)
                return BadRequest(new { mensaje = "ID de usuario inválido" });

            if (usuarioId != User.GetUserId())
                return Forbid();

            var mensajes = await _service.ObtenerNoLeidosAsync(usuarioId);

            if (mensajes.Count == 0)
                return Ok(new List<MensajeMovilDTO>());  // Retorna lista vacía, no error

            return Ok(mensajes);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener mensajes no leídos: {ex.Message}" });
        }
    }
}
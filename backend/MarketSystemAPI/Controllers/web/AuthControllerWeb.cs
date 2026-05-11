using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Services.Web;

namespace MarketSystemAPI.Controllers.Web;

[ApiController]
[Route("api/[controller]")]
public class AuthWebController : ControllerBase
{
    private readonly AuthServiceWeb _service;

    public AuthWebController(AuthServiceWeb service)
    {
        _service = service;
    }

    // POST /api/AuthWeb/registro
    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroRequestWeb request)
    {
        if (string.IsNullOrEmpty(request.Nombre) ||
            string.IsNullOrEmpty(request.Apellido) ||
            string.IsNullOrEmpty(request.Correo) ||
            string.IsNullOrEmpty(request.Contrasena))
        {
            return BadRequest(new { mensaje = "Todos los campos son obligatorios" });
        }

        var (exito, mensaje, datos) = await _service.RegistrarAsync(request);

        if (!exito)
            return Conflict(new { mensaje });

        return StatusCode(201, datos);
    }

    // POST /api/AuthWeb/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestWeb request)
    {
        if (string.IsNullOrEmpty(request.Correo) ||
            string.IsNullOrEmpty(request.Contrasena))
        {
            return BadRequest(new { mensaje = "Correo y contraseña son obligatorios" });
        }

        var (exito, statusCode, mensaje, datos) = await _service.LoginAsync(request);

        return statusCode switch
        {
            200 => Ok(datos),
            401 => Unauthorized(new { mensaje }),
            404 => NotFound(new { mensaje }),
            _   => StatusCode(500, new { mensaje })
        };
    }
}

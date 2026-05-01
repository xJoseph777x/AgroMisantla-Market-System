using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Auth;
using MarketSystemAPI.Services;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    // ================================================================
    // POST /api/auth/registro
    // Solo permite registrar clientes
    // ================================================================
    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroRequestDTO request)
    {
        // Validar que vengan todos los campos
        if (string.IsNullOrEmpty(request.Nombre) ||
            string.IsNullOrEmpty(request.Apellido) ||
            string.IsNullOrEmpty(request.Correo) ||
            string.IsNullOrEmpty(request.Contrasena))
        {
            return BadRequest(new { mensaje = "Todos los campos son obligatorios" });
        }

        var (exito, mensaje, datos) = await _authService.RegistrarAsync(request);

        // Correo ya existe → 409 Conflict
        if (!exito)
            return Conflict(new { mensaje });

        // Registro exitoso → 201 Created
        return StatusCode(201, datos);
    }

    // ================================================================
    // POST /api/auth/login
    // Devuelve token + idRol para que la app sepa qué panel mostrar
    // ================================================================
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
    {
        // Validar que vengan los campos
        if (string.IsNullOrEmpty(request.Correo) ||
            string.IsNullOrEmpty(request.Contrasena))
        {
            return BadRequest(new { mensaje = "Correo y contraseña son obligatorios" });
        }

        var (exito, statusCode, mensaje, datos) = await _authService.LoginAsync(request);

        return statusCode switch
        {
            200 => Ok(datos),                                    // Login exitoso
            401 => Unauthorized(new { mensaje }),                // Contraseña incorrecta
            404 => NotFound(new { mensaje }),                    // Correo no existe
            _ => StatusCode(500, new { mensaje })              // Error inesperado
        };
    }
}
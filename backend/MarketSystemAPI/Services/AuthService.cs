using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Auth;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // ================================================================
    // REGISTRO — Solo permite crear clientes (idRol = 3)
    // ================================================================
    public async Task<(bool exito, string mensaje, RegistroResponseDTO? datos)> RegistrarAsync(RegistroRequestDTO request)
    {
        bool correoExiste = await _db.Usuarios
            .AnyAsync(u => u.Correo == request.Correo);

        if (correoExiste)
            return (false, "El correo ya está registrado", null);

        var persona = new Persona
        {
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            RolId = 3,
            FechaCreacion = DateTime.Now
        };

        _db.Personas.Add(persona);
        await _db.SaveChangesAsync();

        var usuario = new Usuario
        {
            IdPersona = persona.IdPersona,
            Correo = request.Correo,
            Contrasena = request.Contrasena,
            Activo = true
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        var cliente = new Cliente
        {
            IdPersona = persona.IdPersona,
            Activo = true
        };

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();

        var response = new RegistroResponseDTO
        {
            Mensaje = "Registro exitoso",
            Correo = request.Correo,
            IdRol = 3
        };

        return (true, "Registro exitoso", response);
    }

    // LOGIN — Valida correo, contraseña y devuelve JWT + idRol
    public async Task<(bool exito, int statusCode, string mensaje, LoginResponseDTO? datos)> LoginAsync(LoginRequestDTO request)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Persona)
            .FirstOrDefaultAsync(u => u.Correo == request.Correo);

        if (usuario == null)
            return (false, 404, "El correo no está registrado", null);

        if (usuario.Contrasena != request.Contrasena)
            return (false, 401, "Contraseña incorrecta", null);

        if (!usuario.Activo)
            return (false, 401, "Usuario inactivo", null);

        var token = GenerarToken(usuario);

        var response = new LoginResponseDTO
        {
            Token = token,
            Mensaje = "Login exitoso",
            IdRol = usuario.Persona!.RolId,
            Nombre = usuario.Persona.Nombre,
            Apellido = usuario.Persona.Apellido,
            IdUsuario = usuario.IdUsuario
        };

        return (true, 200, "Login exitoso", response);
    }

    // GENERAR JWT
    private string GenerarToken(Usuario usuario)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new Exception("JWT Key no configurada");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Persona!.RolId.ToString()),
            new Claim("idRol", usuario.Persona.RolId.ToString()),
            new Claim("nombre", usuario.Persona.Nombre)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

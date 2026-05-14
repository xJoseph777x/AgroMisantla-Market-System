using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Mensajes;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Services;

public class MensajeService
{
    private readonly AppDbContext _db;

    public MensajeService(AppDbContext db)
    {
        _db = db;
    }

    // ================================================================
    // POST /api/Mensaje — Enviar mensaje
    // ================================================================
    public async Task<(bool exito, string mensaje, MensajeMovilDTO? datos)> EnviarMensajeAsync(EnviarMensajeRequestDTO request)
    {
        // Validar que no sea el mismo usuario
        if (request.RemitenteId == request.DestinatarioId)
            return (false, "No puedes enviar un mensaje a ti mismo", null);

        // Validar que ambos usuarios existan
        var remitente = await _db.Usuarios.Include(u => u.Persona).FirstOrDefaultAsync(u => u.IdUsuario == request.RemitenteId);
        var destinatario = await _db.Usuarios.Include(u => u.Persona).FirstOrDefaultAsync(u => u.IdUsuario == request.DestinatarioId);

        if (remitente == null)
            return (false, "El usuario remitente no existe", null);

        if (destinatario == null)
            return (false, "El usuario destinatario no existe", null);

        // Crear mensaje
        var mensaje = new MensajeMovil
        {
            RemitenteId = request.RemitenteId,
            DestinatarioId = request.DestinatarioId,
            Contenido = request.Contenido,
            Leido = false,
            FechaEnvio = DateTime.Now
        };

        _db.MensajesMovil.Add(mensaje);
        await _db.SaveChangesAsync();

        var dto = new MensajeMovilDTO
        {
            IdMensaje = mensaje.IdMensaje,
            RemitenteId = mensaje.RemitenteId,
            RemitenteNombre = $"{remitente.Persona!.Nombre} {remitente.Persona.Apellido}",
            DestinatarioId = mensaje.DestinatarioId,
            DestinatarioNombre = $"{destinatario.Persona!.Nombre} {destinatario.Persona.Apellido}",
            Contenido = mensaje.Contenido,
            Leido = mensaje.Leido,
            FechaEnvio = mensaje.FechaEnvio
        };

        return (true, "Mensaje enviado exitosamente", dto);
    }

    // ================================================================
    // GET /api/Mensaje/{usuarioId} — Obtener conversaciones del usuario
    // ================================================================
    public async Task<List<MensajeMovilDTO>> ObtenerConversacionesAsync(int usuarioId)
    {
        return await _db.MensajesMovil
            .Include(m => m.Remitente)
                .ThenInclude(u => u.Persona)
            .Include(m => m.Destinatario)
                .ThenInclude(u => u.Persona)
            .Where(m => m.RemitenteId == usuarioId || m.DestinatarioId == usuarioId)
            .Select(m => new MensajeMovilDTO
            {
                IdMensaje = m.IdMensaje,
                RemitenteId = m.RemitenteId,
                RemitenteNombre = $"{m.Remitente!.Persona!.Nombre} {m.Remitente.Persona.Apellido}",
                DestinatarioId = m.DestinatarioId,
                DestinatarioNombre = $"{m.Destinatario!.Persona!.Nombre} {m.Destinatario.Persona.Apellido}",
                Contenido = m.Contenido,
                Leido = m.Leido,
                FechaEnvio = m.FechaEnvio
            })
            .OrderByDescending(m => m.FechaEnvio)
            .ToListAsync();
    }

    // ================================================================
    // GET /api/Mensaje/con/{usuarioId} — Obtener mensajes con un usuario específico
    // ================================================================
    public async Task<List<MensajeMovilDTO>> ObtenerConversacionConAsync(int usuarioActualId, int otroUsuarioId)
    {
        return await _db.MensajesMovil
            .Include(m => m.Remitente)
                .ThenInclude(u => u.Persona)
            .Include(m => m.Destinatario)
                .ThenInclude(u => u.Persona)
            .Where(m =>
                (m.RemitenteId == usuarioActualId && m.DestinatarioId == otroUsuarioId) ||
                (m.RemitenteId == otroUsuarioId && m.DestinatarioId == usuarioActualId)
            )
            .Select(m => new MensajeMovilDTO
            {
                IdMensaje = m.IdMensaje,
                RemitenteId = m.RemitenteId,
                RemitenteNombre = $"{m.Remitente!.Persona!.Nombre} {m.Remitente.Persona.Apellido}",
                DestinatarioId = m.DestinatarioId,
                DestinatarioNombre = $"{m.Destinatario!.Persona!.Nombre} {m.Destinatario.Persona.Apellido}",
                Contenido = m.Contenido,
                Leido = m.Leido,
                FechaEnvio = m.FechaEnvio
            })
            .OrderBy(m => m.FechaEnvio)
            .ToListAsync();
    }

    // ================================================================
    // PUT /api/Mensaje/{mensajeId}/leer — Marcar mensaje como leído
    // ================================================================
    public async Task<(bool exito, string mensaje)> MarcarComoleidoAsync(int mensajeId)
    {
        var mensaje = await _db.MensajesMovil.FirstOrDefaultAsync(m => m.IdMensaje == mensajeId);

        if (mensaje == null)
            return (false, $"Mensaje con ID {mensajeId} no encontrado");

        mensaje.Leido = true;
        _db.MensajesMovil.Update(mensaje);
        await _db.SaveChangesAsync();

        return (true, "Mensaje marcado como leído");
    }

    // ================================================================
    // GET /api/Mensaje/no-leidos/{usuarioId} — Obtener mensajes no leídos
    // ================================================================
    public async Task<List<MensajeMovilDTO>> ObtenerNoLeidosAsync(int usuarioId)
    {
        return await _db.MensajesMovil
            .Include(m => m.Remitente)
                .ThenInclude(u => u.Persona)
            .Include(m => m.Destinatario)
                .ThenInclude(u => u.Persona)
            .Where(m => m.DestinatarioId == usuarioId && !m.Leido)
            .Select(m => new MensajeMovilDTO
            {
                IdMensaje = m.IdMensaje,
                RemitenteId = m.RemitenteId,
                RemitenteNombre = $"{m.Remitente!.Persona!.Nombre} {m.Remitente.Persona.Apellido}",
                DestinatarioId = m.DestinatarioId,
                DestinatarioNombre = $"{m.Destinatario!.Persona!.Nombre} {m.Destinatario.Persona.Apellido}",
                Contenido = m.Contenido,
                Leido = m.Leido,
                FechaEnvio = m.FechaEnvio
            })
            .OrderByDescending(m => m.FechaEnvio)
            .ToListAsync();
    }
}
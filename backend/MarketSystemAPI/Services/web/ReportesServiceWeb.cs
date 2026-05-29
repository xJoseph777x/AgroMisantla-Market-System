using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Reportes;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketSystemAPI.Services.Web;

public class ReportesServiceWeb
{
    private readonly AppDbContext _db;

    public ReportesServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ReporteListadoWeb>> ListarAsync(string? buscar, string? estado)
    {
        var query = _db.ReportesVendedor
            .Include(r => r.VendedorReportado)
                .ThenInclude(v => v!.Persona)
            .Include(r => r.UsuarioReportante)
                .ThenInclude(u => u!.Persona)
            .Include(r => r.EstadoReporte)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(r => r.EstadoReporte!.Nombre == estado);

        var reportes = await query
            .OrderByDescending(r => r.FechaReporte)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.ToLower();
            reportes = reportes.Where(r =>
                r.VendedorReportado!.Persona!.Nombre.ToLower().Contains(buscar) ||
                r.VendedorReportado.Persona.Apellido.ToLower().Contains(buscar) ||
                r.UsuarioReportante!.Persona!.Nombre.ToLower().Contains(buscar) ||
                r.Motivo.ToLower().Contains(buscar)
            ).ToList();
        }

        return reportes.Select(r => new ReporteListadoWeb
        {
            IdReporte = r.IdReporte,
            AgricultorReportado = $"{r.VendedorReportado!.Persona!.Nombre} {r.VendedorReportado.Persona.Apellido}",
            ReportadoPor = $"{r.UsuarioReportante!.Persona!.Nombre} {r.UsuarioReportante.Persona.Apellido}",
            Motivo = r.Motivo,
            FechaReporte = r.FechaReporte,
            Estado = r.EstadoReporte!.Nombre
        }).ToList();
    }

    public async Task<ReporteDetalleWeb?> ObtenerPorIdAsync(int idReporte)
    {
        var r = await _db.ReportesVendedor
            .Include(r => r.VendedorReportado)
                .ThenInclude(v => v!.Persona)
            .Include(r => r.UsuarioReportante)
                .ThenInclude(u => u!.Persona)
            .Include(r => r.EstadoReporte)
            .FirstOrDefaultAsync(r => r.IdReporte == idReporte);

        if (r == null) return null;

        return new ReporteDetalleWeb
        {
            IdReporte = r.IdReporte,
            AgricultorReportado = $"{r.VendedorReportado!.Persona!.Nombre} {r.VendedorReportado.Persona.Apellido}",
            IdVendedorReportado = r.IdVendedorReportado,
            ReportadoPor = $"{r.UsuarioReportante!.Persona!.Nombre} {r.UsuarioReportante.Persona.Apellido}",
            Motivo = r.Motivo,
            Descripcion = r.Descripcion,
            FechaReporte = r.FechaReporte,
            FechaResolucion = r.FechaResolucion,
            Estado = r.EstadoReporte!.Nombre,
            IdEstado = r.IdEstado
        };
    }

    public async Task<(bool exito, string mensaje)> CambiarEstadoAsync(int idReporte, string nuevoEstado)
    {
        var estadosValidos = new[] { "pendiente", "en_revision", "resuelto", "rechazado" };
        if (!estadosValidos.Contains(nuevoEstado))
            return (false, "Estado no valido");

        var estadoEntidad = await _db.EstadosReporte
            .FirstOrDefaultAsync(e => e.Nombre == nuevoEstado);
        if (estadoEntidad == null)
            return (false, "Estado no encontrado en la base de datos");

        var reporte = await _db.ReportesVendedor.FindAsync(idReporte);
        if (reporte == null) return (false, "Reporte no encontrado");

        reporte.IdEstado = estadoEntidad.IdEstado;

        if (nuevoEstado == "resuelto" || nuevoEstado == "rechazado")
            reporte.FechaResolucion = DateTime.Now;

        await _db.SaveChangesAsync();
        return (true, $"Reporte cambiado a '{nuevoEstado}'");
    }

    public async Task<(bool exito, string mensaje, ReporteCreadoDTO? datos)> CrearReporteAsync(CrearReporteDTO request)
    {
        // Validar que el vendedor exista
        var vendedor = await _db.Vendedores.FindAsync(request.IdVendedorReportado);
        if (vendedor == null)
            return (false, "El vendedor reportado no existe", null);

        // Validar que el usuario exista
        var usuario = await _db.Usuarios.FindAsync(request.IdUsuarioReportante);
        if (usuario == null)
            return (false, "El usuario reportante no existe", null);

        // Validar que no sea el mismo usuario
        if (vendedor.IdPersona == usuario.IdPersona)
            return (false, "No puedes reportarte a ti mismo", null);

        // Validar motivo
        if (string.IsNullOrWhiteSpace(request.Motivo))
            return (false, "El motivo es obligatorio", null);

        // Obtener estado por defecto (pendiente)
        var estadoPendiente = await _db.EstadosReporte
            .FirstOrDefaultAsync(e => e.Nombre == "pendiente");

        if (estadoPendiente == null)
            return (false, "No se encontró el estado pendiente", null);

        // Crear reporte
        var reporte = new ReporteVendedor
        {
            IdVendedorReportado = request.IdVendedorReportado,
            IdUsuarioReportante = request.IdUsuarioReportante,
            Motivo = request.Motivo,
            Descripcion = request.Descripcion,
            IdEstado = estadoPendiente.IdEstado,
            FechaReporte = DateTime.Now
        };

        _db.ReportesVendedor.Add(reporte);
        await _db.SaveChangesAsync();

        return (true, "Reporte creado exitosamente", new ReporteCreadoDTO
        {
            IdReporte = reporte.IdReporte,
            Mensaje = "Reporte creado exitosamente"
        });
    }

    // ================================================================
    // POST - Crear reporte de VENDEDOR a CLIENTE
    // ================================================================
    public async Task<(bool exito, string mensaje, ReporteCreadoDTO? datos)> CrearReporteClienteAsync(CrearReporteClienteDTO request)
    {
        try
        {
            // Buscar cliente por idUsuario → idPersona → idCliente
            var usuarioCliente = await _db.Usuarios.FindAsync(request.ClienteId);
            if (usuarioCliente == null)
                return (false, "El usuario cliente no existe", null);

            var cliente = await _db.Clientes
                .FirstOrDefaultAsync(c => c.IdPersona == usuarioCliente.IdPersona);
            if (cliente == null)
                return (false, "El cliente reportado no existe", null);

            // Validar que el usuario exista
            var usuario = await _db.Usuarios.FindAsync(request.ReportadoPorId);
            if (usuario == null)
                return (false, "El usuario reportante no existe", null);

            // Validar que el usuario sea vendedor (rolId = 2)
            var persona = await _db.Personas.FindAsync(usuario.IdPersona);
            if (persona == null || persona.RolId != 2)
                return (false, "Solo los vendedores pueden reportar a clientes", null);

            // Validar motivo
            if (string.IsNullOrWhiteSpace(request.Motivo))
                return (false, "El motivo es obligatorio", null);

            // Obtener estado por defecto (pendiente)
            var estadoPendiente = await _db.EstadosReporte
                .FirstOrDefaultAsync(e => e.Nombre == "pendiente");

            if (estadoPendiente == null)
                return (false, "No se encontró el estado pendiente", null);

            // Crear reporte
            var reporte = new ReporteCliente
            {
                ClienteId = cliente.IdCliente,
                ReportadoPorId = request.ReportadoPorId,
                Motivo = request.Motivo,
                Descripcion = request.Descripcion ?? string.Empty,
                EstadoId = estadoPendiente.IdEstado,  // ← CORREGIDO: IdEstado, no IdEstadoReporte
                FechaReporte = DateTime.Now
            };

            _db.ReportesCliente.Add(reporte);
            await _db.SaveChangesAsync();

            return (true, "Reporte creado exitosamente", new ReporteCreadoDTO
            {
                IdReporte = reporte.IdReporte,
                Mensaje = "Reporte creado exitosamente"
            });
        }
        catch (DbUpdateException ex)
        {
            var innerMessage = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Error de BD: {innerMessage}", null);
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}", null);
        }
    }
    // ================================================================
    // LISTAR reportes de clientes (para web)
    // ================================================================
    public async Task<List<ReporteClienteListadoWeb>> ListarReportesClienteAsync(string? buscar, string? estado)
    {
        var query = _db.ReportesCliente
            .Include(r => r.ClienteReportado)
                .ThenInclude(c => c!.Persona)
            .Include(r => r.UsuarioReportante)
                .ThenInclude(u => u!.Persona)
            .Include(r => r.EstadoReporte)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(r => r.EstadoReporte!.Nombre == estado);

        var reportes = await query
            .OrderByDescending(r => r.FechaReporte)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.ToLower();
            reportes = reportes.Where(r =>
                (r.ClienteReportado!.Persona!.Nombre.ToLower().Contains(buscar) ||
                 r.ClienteReportado.Persona.Apellido.ToLower().Contains(buscar)) ||
                (r.UsuarioReportante!.Persona!.Nombre.ToLower().Contains(buscar) ||
                 r.UsuarioReportante.Persona.Apellido.ToLower().Contains(buscar)) ||
                r.Motivo.ToLower().Contains(buscar)
            ).ToList();
        }

        return reportes.Select(r => new ReporteClienteListadoWeb
        {
            IdReporte = r.IdReporte,
            ClienteReportado = $"{r.ClienteReportado!.Persona!.Nombre} {r.ClienteReportado.Persona.Apellido}",
            ReportadoPor = $"{r.UsuarioReportante!.Persona!.Nombre} {r.UsuarioReportante.Persona.Apellido}",
            Motivo = r.Motivo,
            FechaReporte = r.FechaReporte,
            Estado = r.EstadoReporte!.Nombre
        }).ToList();
    }

    // ================================================================
    // OBTENER detalle de reporte de cliente por ID
    // ================================================================
    public async Task<ReporteClienteDetalleWeb?> ObtenerReporteClientePorIdAsync(int idReporte)
    {
        var r = await _db.ReportesCliente
            .Include(r => r.ClienteReportado)
                .ThenInclude(c => c!.Persona)
            .Include(r => r.UsuarioReportante)
                .ThenInclude(u => u!.Persona)
            .Include(r => r.EstadoReporte)
            .FirstOrDefaultAsync(r => r.IdReporte == idReporte);

        if (r == null) return null;

        return new ReporteClienteDetalleWeb
        {
            IdReporte = r.IdReporte,
            ClienteReportado = $"{r.ClienteReportado!.Persona!.Nombre} {r.ClienteReportado.Persona.Apellido}",
            IdClienteReportado = r.ClienteId,
            ReportadoPor = $"{r.UsuarioReportante!.Persona!.Nombre} {r.UsuarioReportante.Persona.Apellido}",
            Motivo = r.Motivo,
            Descripcion = r.Descripcion,
            FechaReporte = r.FechaReporte,
            FechaResolucion = r.FechaResolucion,
            Estado = r.EstadoReporte!.Nombre,
            IdEstado = r.EstadoId
        };
    }

    // ================================================================
    // CAMBIAR ESTADO de reporte de cliente
    // ================================================================
    public async Task<(bool exito, string mensaje)> CambiarEstadoReporteClienteAsync(int idReporte, string nuevoEstado)
    {
        var estadosValidos = new[] { "pendiente", "en_revision", "resuelto", "rechazado" };
        if (!estadosValidos.Contains(nuevoEstado))
            return (false, "Estado no válido");

        var estadoEntidad = await _db.EstadosReporte
            .FirstOrDefaultAsync(e => e.Nombre == nuevoEstado);
        if (estadoEntidad == null)
            return (false, "Estado no encontrado en la base de datos");

        var reporte = await _db.ReportesCliente.FindAsync(idReporte);
        if (reporte == null) return (false, "Reporte no encontrado");

        reporte.EstadoId = estadoEntidad.IdEstado;

        if (nuevoEstado == "resuelto" || nuevoEstado == "rechazado")
            reporte.FechaResolucion = DateTime.Now;

        await _db.SaveChangesAsync();
        return (true, $"Reporte cambiado a '{nuevoEstado}'");
    }

}

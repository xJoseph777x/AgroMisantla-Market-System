using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Web;

namespace MarketSystemAPI.Services.Web;

public class ReportesServiceWeb
{
    private readonly AppDbContext _db;

    public ReportesServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    // Listado con filtros por texto y estado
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

        // Filtro por texto en memoria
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

    // Detalle de un reporte por id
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

    // Cambiar estado: pendiente | en_revision | resuelto | rechazado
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

        reporte.IdEstado = estadoEntidad.IdEstadoReporte;

        // Registrar fecha de resolucion si se cierra el reporte
        if (nuevoEstado == "resuelto" || nuevoEstado == "rechazado")
            reporte.FechaResolucion = DateTime.Now;

        await _db.SaveChangesAsync();
        return (true, $"Reporte cambiado a '{nuevoEstado}'");
    }
}

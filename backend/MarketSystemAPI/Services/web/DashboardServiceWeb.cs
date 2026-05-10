using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Web;

namespace MarketSystemAPI.Services.Web;

public class DashboardServiceWeb
{
    private readonly AppDbContext _db;

    public DashboardServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    // Conteos generales para las tarjetas del dashboard
    public async Task<DashboardStatsWeb> ObtenerStatsAsync()
    {
        var totalAgricultores = await _db.Vendedores.CountAsync();
        var totalPublicaciones = await _db.Productos.CountAsync();
        var totalReportes = await _db.ReportesVendedor
            .Include(r => r.EstadoReporte)
            .CountAsync(r => r.EstadoReporte!.Nombre == "pendiente" || r.EstadoReporte!.Nombre == "en_revision");
        var totalCategorias = await _db.Categorias.CountAsync();

        return new DashboardStatsWeb
        {
            TotalAgricultores = totalAgricultores,
            TotalPublicaciones = totalPublicaciones,
            TotalReportes = totalReportes,
            TotalCategorias = totalCategorias
        };
    }

    // Ultimos 5 agricultores registrados
    public async Task<List<AgricultorListadoWeb>> ObtenerAgricultoresRecientesAsync()
    {
        var vendedores = await _db.Vendedores
            .Include(v => v.Persona)
                .ThenInclude(p => p!.Usuario)
            .OrderByDescending(v => v.Persona!.FechaCreacion)
            .Take(5)
            .ToListAsync();

        var resultado = new List<AgricultorListadoWeb>();

        foreach (var v in vendedores)
        {
            // Telefono principal
            var telefono = await _db.Telefonos
                .Include(t => t.TipoTelefono)
                .FirstOrDefaultAsync(t => t.IdPersona == v.IdPersona);

            // Direccion principal
            var direccion = await _db.Direcciones
                .FirstOrDefaultAsync(d => d.IdPersona == v.IdPersona && d.Principal);

            resultado.Add(new AgricultorListadoWeb
            {
                IdVendedor = v.IdVendedor,
                IdPersona = v.IdPersona,
                NombreCompleto = $"{v.Persona!.Nombre} {v.Persona.Apellido}",
                Correo = v.Persona.Usuario?.Correo ?? "",
                Telefono = telefono?.Numero ?? "",
                TipoTelefono = telefono?.TipoTelefono?.Nombre ?? "",
                Municipio = direccion?.Municipio ?? "",
                Ciudad = direccion?.Ciudad ?? "",
                Verificado = v.Verificado,
                FechaRegistro = v.Persona.FechaCreacion,
                Activo = v.Persona.Usuario?.Activo ?? false
            });
        }

        return resultado;
    }

    // Reportes pendientes y en revision para el dashboard
    public async Task<List<ReporteListadoWeb>> ObtenerReportesPendientesAsync()
    {
        var reportes = await _db.ReportesVendedor
            .Include(r => r.VendedorReportado)
                .ThenInclude(v => v!.Persona)
            .Include(r => r.UsuarioReportante)
                .ThenInclude(u => u!.Persona)
            .Include(r => r.EstadoReporte)
            .Where(r => r.EstadoReporte!.Nombre == "pendiente" || r.EstadoReporte!.Nombre == "en_revision")
            .OrderByDescending(r => r.FechaReporte)
            .Take(10)
            .ToListAsync();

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
}

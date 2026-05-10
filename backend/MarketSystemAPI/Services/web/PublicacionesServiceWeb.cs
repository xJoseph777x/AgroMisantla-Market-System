using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Web;

namespace MarketSystemAPI.Services.Web;

public class PublicacionesServiceWeb
{
    private readonly AppDbContext _db;

    public PublicacionesServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    // Listado con filtros por nombre, estado y categoria
    public async Task<List<PublicacionListadoWeb>> ListarAsync(string? buscar, string? estado, string? categoria)
    {
        var query = _db.Productos
            .Include(p => p.Vendedor)
                .ThenInclude(v => v!.Persona)
            .Include(p => p.Categoria)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Activo == estado);

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(p => p.Categoria!.Nombre == categoria);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(buscar) ||
                p.Vendedor!.Persona!.Nombre.ToLower().Contains(buscar) ||
                p.Vendedor.Persona.Apellido.ToLower().Contains(buscar));
        }

        var productos = await query
            .OrderByDescending(p => p.FechaPublicacion)
            .ToListAsync();

        return productos.Select(p => new PublicacionListadoWeb
        {
            IdProducto = p.IdProducto,
            Nombre = p.Nombre,
            Agricultor = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
            Categoria = p.Categoria?.Nombre ?? "",
            Precio = p.Precio,
            Existencias = p.Existencias,
            FechaPublicacion = p.FechaPublicacion,
            Estado = p.Activo
        }).ToList();
    }

    // Detalle de una publicacion por id
    public async Task<PublicacionDetalleWeb?> ObtenerPorIdAsync(int idProducto)
    {
        var p = await _db.Productos
            .Include(p => p.Vendedor)
                .ThenInclude(v => v!.Persona)
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.IdProducto == idProducto);

        if (p == null) return null;

        return new PublicacionDetalleWeb
        {
            IdProducto = p.IdProducto,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            Agricultor = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
            IdVendedor = p.IdVendedor,
            Categoria = p.Categoria?.Nombre ?? "",
            IdCategoria = p.IdCategoria,
            Precio = p.Precio,
            Existencias = p.Existencias,
            FechaPublicacion = p.FechaPublicacion,
            Estado = p.Activo
        };
    }

    // Cambiar estado: disponible | agotado | descontinuado
    public async Task<(bool exito, string mensaje)> CambiarEstadoAsync(int idProducto, string nuevoEstado)
    {
        var estadosValidos = new[] { "disponible", "agotado", "descontinuado" };
        if (!estadosValidos.Contains(nuevoEstado))
            return (false, "Estado no valido");

        var producto = await _db.Productos.FindAsync(idProducto);
        if (producto == null) return (false, "Publicacion no encontrada");

        producto.Activo = nuevoEstado;
        await _db.SaveChangesAsync();

        return (true, $"Estado cambiado a '{nuevoEstado}'");
    }
}

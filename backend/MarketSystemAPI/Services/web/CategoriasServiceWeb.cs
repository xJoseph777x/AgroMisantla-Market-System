using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Services.Web;

public class CategoriasServiceWeb
{
    private readonly AppDbContext _db;

    public CategoriasServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    // Listado con conteo de productos por categoria
    public async Task<List<CategoriaListadoWeb>> ListarAsync(string? buscar)
    {
        var categorias = await _db.Categorias
            .Include(c => c.Productos)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.ToLower();
            categorias = categorias
                .Where(c => c.Nombre.ToLower().Contains(buscar))
                .ToList();
        }

        return categorias.Select(c => new CategoriaListadoWeb
        {
            IdCategoria = c.IdCategoria,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            TotalProductos = c.Productos.Count,
            Activo = c.Activo
        }).ToList();
    }

    // Crear categoria nueva
    public async Task<(bool exito, string mensaje)> CrearAsync(CategoriaFormWeb request)
    {
        bool nombreExiste = await _db.Categorias
            .AnyAsync(c => c.Nombre.ToLower() == request.Nombre.ToLower());
        if (nombreExiste)
            return (false, "Ya existe una categoria con ese nombre");

        var categoria = new CategoriaWeb
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Activo = true
        };

        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();

        return (true, "Categoria creada correctamente");
    }

    // Editar categoria existente
    public async Task<(bool exito, string mensaje)> EditarAsync(int idCategoria, CategoriaFormWeb request)
    {
        var categoria = await _db.Categorias.FindAsync(idCategoria);
        if (categoria == null) return (false, "Categoria no encontrada");

        bool nombreRepetido = await _db.Categorias
            .AnyAsync(c => c.Nombre.ToLower() == request.Nombre.ToLower() && c.IdCategoria != idCategoria);
        if (nombreRepetido)
            return (false, "Ya existe otra categoria con ese nombre");

        categoria.Nombre = request.Nombre;
        categoria.Descripcion = request.Descripcion;

        await _db.SaveChangesAsync();
        return (true, "Categoria actualizada correctamente");
    }

    // Activar o desactivar categoria
    public async Task<(bool exito, string mensaje)> CambiarEstadoAsync(int idCategoria)
    {
        var categoria = await _db.Categorias.FindAsync(idCategoria);
        if (categoria == null) return (false, "Categoria no encontrada");

        categoria.Activo = !categoria.Activo;
        await _db.SaveChangesAsync();

        string estado = categoria.Activo ? "activada" : "desactivada";
        return (true, $"Categoria {estado} correctamente");
    }

    // Eliminar categoria si no tiene productos asociados
    public async Task<(bool exito, string mensaje)> EliminarAsync(int idCategoria)
    {
        var categoria = await _db.Categorias
            .Include(c => c.Productos)
            .FirstOrDefaultAsync(c => c.IdCategoria == idCategoria);

        if (categoria == null) return (false, "Categoria no encontrada");

        if (categoria.Productos.Any())
            return (false, "No se puede eliminar una categoria con productos asociados");

        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();

        return (true, "Categoria eliminada correctamente");
    }
}

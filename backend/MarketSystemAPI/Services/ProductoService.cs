// Services/ProductoService.cs
using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Productos;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Services;

public class ProductoService
{
    private readonly AppDbContext _db;

    public ProductoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductoMovilDTO>> ObtenerTodosAsync()
    {
        return await _db.ProductosMovil
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
            .Include(p => p.Imagenes)
            .Where(p => p.Activo == "disponible")
            .Select(p => new ProductoMovilDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Existencias = p.Existencias,
                Activo = p.Activo,
                CategoriaNombre = p.Categoria!.Nombre,
                VendedorId = p.Vendedor!.IdVendedor,
                VendedorNombre = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
                Imagenes = p.Imagenes
                    .OrderBy(i => i.Orden)
                    .Select(i => new ImagenMovilDTO
                    {
                        IdImagen = i.IdImagen,
                        Url = i.Url,
                        Orden = i.Orden,
                        Principal = i.Principal
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<ProductoMovilDTO?> ObtenerPorIdAsync(int id)
    {
        return await _db.ProductosMovil
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
            .Include(p => p.Imagenes)
            .Where(p => p.IdProducto == id)
            .Select(p => new ProductoMovilDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Existencias = p.Existencias,
                Activo = p.Activo,
                CategoriaNombre = p.Categoria!.Nombre,
                VendedorId = p.Vendedor!.IdVendedor,
                VendedorNombre = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
                Imagenes = p.Imagenes
                    .OrderBy(i => i.Orden)
                    .Select(i => new ImagenMovilDTO
                    {
                        IdImagen = i.IdImagen,
                        Url = i.Url,
                        Orden = i.Orden,
                        Principal = i.Principal
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProductoMovilDTO>> ObtenerPorCategoriaAsync(string nombreCategoria)
    {
        return await _db.ProductosMovil
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
            .Include(p => p.Imagenes)
            .Where(p => p.Categoria!.Nombre == nombreCategoria && p.Activo == "disponible")
            .Select(p => new ProductoMovilDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Existencias = p.Existencias,
                Activo = p.Activo,
                CategoriaNombre = p.Categoria!.Nombre,
                VendedorId = p.Vendedor!.IdVendedor,
                VendedorNombre = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
                Imagenes = p.Imagenes
                    .OrderBy(i => i.Orden)
                    .Select(i => new ImagenMovilDTO
                    {
                        IdImagen = i.IdImagen,
                        Url = i.Url,
                        Orden = i.Orden,
                        Principal = i.Principal
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<List<ProductoMovilDTO>> ObtenerPorNombreAsync(string nombre)
    {
        return await _db.ProductosMovil
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
            .Include(p => p.Imagenes)
            .Where(p => p.Nombre.Contains(nombre) && p.Activo == "disponible")
            .Select(p => new ProductoMovilDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Existencias = p.Existencias,
                Activo = p.Activo,
                CategoriaNombre = p.Categoria!.Nombre,
                VendedorId = p.Vendedor!.IdVendedor,
                VendedorNombre = $"{p.Vendedor!.Persona!.Nombre} {p.Vendedor.Persona.Apellido}",
                Imagenes = p.Imagenes
                    .OrderBy(i => i.Orden)
                    .Select(i => new ImagenMovilDTO
                    {
                        IdImagen = i.IdImagen,
                        Url = i.Url,
                        Orden = i.Orden,
                        Principal = i.Principal
                    })
                    .ToList()
            })
            .ToListAsync();
    }
}
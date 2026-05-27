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
        return await _db.Productos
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
        return await _db.Productos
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
        return await _db.Productos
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
        return await _db.Productos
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

    public async Task<List<ProductoMovilDTO>> ObtenerPorUbicacionAsync(string? municipio, string? ciudad, string? estado)
    {
        var query = _db.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
                    .ThenInclude(persona => persona.Direcciones)
            .Include(p => p.Imagenes)
            .Where(p => p.Activo == "disponible");

        // Filtrar por dirección del vendedor
        if (!string.IsNullOrWhiteSpace(municipio))
            query = query.Where(p => p.Vendedor!.Persona!.Direcciones
                .Any(d => d.Municipio.Contains(municipio)));

        if (!string.IsNullOrWhiteSpace(ciudad))
            query = query.Where(p => p.Vendedor!.Persona!.Direcciones
                .Any(d => d.Ciudad != null && d.Ciudad.Contains(ciudad)));

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Vendedor!.Persona!.Direcciones
                .Any(d => d.Estado != null && d.Estado.Contains(estado)));

        return await query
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

    public async Task<(bool exito, string mensaje, ProductoCreadoDTO? datos)> CrearProductoAsync(
    int vendedorId,
    CrearProductoDTO request)
    {
        try
        {
            // Validar que el vendedor exista
            var vendedor = await _db.Vendedores
                .FirstOrDefaultAsync(v => v.IdVendedor == vendedorId);

            if (vendedor == null)
                return (false, "Vendedor no encontrado", null);

            // Validar categoría
            var categoria = await _db.Categorias
                .FirstOrDefaultAsync(c => c.IdCategoria == request.CategoriaId);

            if (categoria == null)
                return (false, "Categoría no encontrada", null);

            // Validar nombre
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return (false, "El nombre del producto es obligatorio", null);

            // Validar precio
            if (request.Precio <= 0)
                return (false, "El precio debe ser mayor a 0", null);

            // Validar existencias
            if (request.Existencias < 0)
                return (false, "Las existencias no pueden ser negativas", null);

            // Crear producto
            var producto = new Producto
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Existencias = request.Existencias,
                VendedorId = vendedorId,
                CategoriaId = request.CategoriaId,
                Activo = "disponible",
                FechaCreacion = DateTime.Now
            };

            _db.Productos.Add(producto);
            await _db.SaveChangesAsync();

            // Agregar imágenes si existen
            if (request.Imagenes.Any())
            {
                var imagenes = request.Imagenes.Select(img => new Imagen
                {
                    ProductId = producto.IdProducto,
                    Url = img.Url,
                    Orden = img.Orden,
                    Principal = img.Principal
                }).ToList();

                _db.Imagenes.AddRange(imagenes);
                await _db.SaveChangesAsync();
            }

            return (true, "Producto creado exitosamente", new ProductoCreadoDTO
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Mensaje = "Producto creado exitosamente"
            });
        }
        catch (Exception ex)
        {
            return (false, $"Error al crear producto: {ex.Message}", null);
        }
    }

    public async Task<(bool exito, string mensaje)> EliminarProductoAsync(int productoId, int vendedorId)
    {
        try
        {
            var producto = await _db.Productos.FindAsync(productoId);

            if (producto == null)
                return (false, "Producto no encontrado");

            // Validar que el vendedor sea el propietario
            if (producto.VendedorId != vendedorId)
                return (false, "No puedes eliminar un producto que no es tuyo");

            // Eliminar imágenes asociadas
            var imagenes = await _db.Imagenes
                .Where(i => i.ProductId == productoId)
                .ToListAsync();

            _db.Imagenes.RemoveRange(imagenes);

            // Eliminar producto
            _db.Productos.Remove(producto);
            await _db.SaveChangesAsync();

            return (true, "Producto eliminado exitosamente");
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar: {ex.Message}");
        }
    }

    public async Task<List<CategoriaDTO>> ObtenerCategoriasAsync()
    {
        return await _db.Categorias
            .Select(c => new CategoriaDTO
            {
                IdCategoria = c.IdCategoria,
                Nombre = c.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<ProductoMovilDTO>> ObtenerPorVendedorAsync(int vendedorId)
    {
        return await _db.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Vendedor)
                .ThenInclude(v => v.Persona)
            .Include(p => p.Imagenes)
            .Where(p => p.VendedorId == vendedorId)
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

    public async Task<(bool exito, string mensaje)> ActualizarProductoAsync(
        int productoId,
        int vendedorId,
        ActualizarProductoDTO request)
    {
        try
        {
            var producto = await _db.Productos
                .Include(p => p.Imagenes)
                .FirstOrDefaultAsync(p => p.IdProducto == productoId);

            if (producto == null)
                return (false, "Producto no encontrado");

            if (producto.VendedorId != vendedorId)
                return (false, "No puedes editar un producto que no es tuyo");

            producto.Nombre = request.Nombre;
            producto.Descripcion = request.Descripcion;
            producto.Precio = (decimal)request.Precio;
            producto.Existencias = request.Existencias;
            producto.CategoriaId = request.CategoriaId;

            if (!string.IsNullOrWhiteSpace(request.Activo))
                producto.Activo = request.Activo;

            if (request.Imagenes != null && request.Imagenes.Any())
            {
                _db.Imagenes.RemoveRange(producto.Imagenes);

                var nuevasImagenes = request.Imagenes.Select(img => new Imagen
                {
                    ProductId = producto.IdProducto,
                    Url = img.Url,
                    Orden = img.Orden,
                    Principal = img.Principal
                }).ToList();

                _db.Imagenes.AddRange(nuevasImagenes);
            }

            await _db.SaveChangesAsync();
            return (true, "Producto actualizado exitosamente");
        }
        catch (Exception ex)
        {
            return (false, $"Error al actualizar: {ex.Message}");
        }
    }
}
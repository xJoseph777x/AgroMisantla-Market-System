using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Productos;
using MarketSystemAPI.Extensions;
using MarketSystemAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _service;
    private readonly AppDbContext _db;

    public ProductoController(ProductoService service, AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    // Verifica que el vendedor pertenezca al usuario autenticado (según el JWT)
    private async Task<bool> EsVendedorDelUsuarioAsync(int vendedorId)
    {
        var usuarioId = User.GetUserId();
        if (usuarioId <= 0) return false;

        return await _db.Vendedores.AnyAsync(v =>
            v.IdVendedor == vendedorId &&
            _db.Usuarios.Any(u => u.IdUsuario == usuarioId && u.IdPersona == v.IdPersona));
    }

    // ================================================================
    // GET /api/Producto
    // Obtener todos los productos disponibles
    // ================================================================
    [HttpGet]
    public async Task<ActionResult<List<ProductoMovilDTO>>> GetAll()
    {
        try
        {
            var productos = await _service.ObtenerTodosAsync();

            if (productos.Count == 0)
                return NotFound(new { mensaje = "No hay productos disponibles" });

            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener productos: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Producto/{id}
    // Obtener un producto específico por ID
    // ================================================================
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductoMovilDTO>> GetById(int id)
    {
        try
        {
            var producto = await _service.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound(new { mensaje = $"Producto con ID {id} no encontrado" });

            return Ok(producto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener producto: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Producto/categoria/{nombre}
    // Filtrar productos por categoría
    // ================================================================
    [HttpGet("categoria/{nombre}")]
    public async Task<ActionResult<List<ProductoMovilDTO>>> GetByCategoria(string nombre)
    {
        try
        {
            if (string.IsNullOrEmpty(nombre))
                return BadRequest(new { mensaje = "El nombre de la categoría no puede estar vacío" });

            var productos = await _service.ObtenerPorCategoriaAsync(nombre);

            if (productos.Count == 0)
                return NotFound(new { mensaje = $"No hay productos en la categoría '{nombre}'" });

            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al filtrar por categoría: {ex.Message}" });
        }
    }

    [HttpGet("nombre/{nombre}")]
    public async Task<ActionResult<List<ProductoMovilDTO>>> GetByNombre(string nombre)
    {
        try
        {
            if (string.IsNullOrEmpty(nombre))
                return BadRequest(new { mensaje = "El nombre no puede estar vacío" });

            var productos = await _service.ObtenerPorNombreAsync(nombre);

            if (productos.Count == 0)
                return NotFound(new { mensaje = $"No hay productos con nombre que contenga '{nombre}'" });

            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al buscar por nombre: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Producto/ubicacion?municipio=&ciudad=&estado=
    // Filtrar productos por ubicación del vendedor
    // ================================================================
    [HttpGet("ubicacion")]
    public async Task<ActionResult<List<ProductoMovilDTO>>> GetByUbicacion(
        [FromQuery] string? municipio,
        [FromQuery] string? ciudad,
        [FromQuery] string? estado)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(municipio) &&
                string.IsNullOrWhiteSpace(ciudad) &&
                string.IsNullOrWhiteSpace(estado))
                return BadRequest(new { mensaje = "Debes proporcionar al menos municipio, ciudad o estado" });

            var productos = await _service.ObtenerPorUbicacionAsync(municipio, ciudad, estado);

            if (productos.Count == 0)
                return NotFound(new { mensaje = "No hay productos disponibles en esa ubicación" });

            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al filtrar por ubicación: {ex.Message}" });
        }
    }

    // ================================================================
    // POST /api/Producto/{vendedorId}
    // Crear un nuevo producto (solo vendedores)
    // ================================================================
    [Authorize]
    [HttpPost("{vendedorId}")]
    public async Task<ActionResult<ProductoCreadoDTO>> CrearProducto(
    int vendedorId,
    [FromBody] CrearProductoDTO request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest(new { mensaje = "El nombre del producto es obligatorio" });

            if (request.Precio <= 0)
                return BadRequest(new { mensaje = "El precio debe ser mayor a 0" });

            if (request.CategoriaId <= 0)
                return BadRequest(new { mensaje = "Debes seleccionar una categoría válida" });

            if (vendedorId <= 0)
                return BadRequest(new { mensaje = "ID de vendedor inválido" });

            if (!await EsVendedorDelUsuarioAsync(vendedorId))
                return Forbid();

            var (exito, mensaje, datos) = await _service.CrearProductoAsync(vendedorId, request);

            if (!exito)
                return BadRequest(new { mensaje });

            return StatusCode(201, new { mensaje, datos });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al crear producto: {ex.Message}" });
        }
    }

    // ================================================================
    // DELETE /api/Producto/{id}?vendedorId={vendedorId}
    // Eliminar un producto (solo el vendedor propietario)
    // ================================================================
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarProducto(int id, [FromQuery] int vendedorId)
    {
        try
        {
            if (id <= 0 || vendedorId <= 0)
                return BadRequest(new { mensaje = "IDs inválidos" });

            if (!await EsVendedorDelUsuarioAsync(vendedorId))
                return Forbid();

            var (exito, mensaje) = await _service.EliminarProductoAsync(id, vendedorId);

            if (!exito)
                return BadRequest(new { mensaje });

            return Ok(new { mensaje });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al eliminar producto: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Producto/categorias
    // Obtener todas las categorías disponibles
    // ================================================================
    [HttpGet("categorias")]
    public async Task<ActionResult<List<CategoriaDTO>>> GetCategorias()
    {
        try
        {
            var categorias = await _service.ObtenerCategoriasAsync();

            if (categorias.Count == 0)
                return NotFound(new { mensaje = "No hay categorías disponibles" });

            return Ok(categorias);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener categorías: {ex.Message}" });
        }
    }

    // ================================================================
    // GET /api/Producto/vendedor/{vendedorId}
    // Obtener todos los productos de un vendedor específico
    // ================================================================
    [HttpGet("vendedor/{vendedorId}")]
    public async Task<ActionResult<List<ProductoMovilDTO>>> GetByVendedor(int vendedorId)
    {
        try
        {
            if (vendedorId <= 0)
                return BadRequest(new { mensaje = "ID de vendedor inválido" });

            var productos = await _service.ObtenerPorVendedorAsync(vendedorId);

            if (productos.Count == 0)
                return NotFound(new { mensaje = "No tienes productos publicados aún" });

            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al obtener productos del vendedor: {ex.Message}" });
        }
    }

    // ================================================================
    // PUT /api/Producto/{productoId}?vendedorId={vendedorId}
    // Actualizar un producto (solo el vendedor propietario)
    // ================================================================
    [Authorize]
    [HttpPut("{productoId}")]
    public async Task<ActionResult> ActualizarProducto(
        int productoId,
        [FromQuery] int vendedorId,
        [FromBody] ActualizarProductoDTO request)
    {
        try
        {
            if (productoId <= 0 || vendedorId <= 0)
                return BadRequest(new { mensaje = "IDs inválidos" });

            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest(new { mensaje = "El nombre del producto es obligatorio" });

            if (request.Precio <= 0)
                return BadRequest(new { mensaje = "El precio debe ser mayor a 0" });

            if (!await EsVendedorDelUsuarioAsync(vendedorId))
                return Forbid();

            var (exito, mensaje) = await _service.ActualizarProductoAsync(productoId, vendedorId, request);

            if (!exito)
                return BadRequest(new { mensaje });

            return Ok(new { mensaje });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = $"Error al actualizar producto: {ex.Message}" });
        }
    }
}
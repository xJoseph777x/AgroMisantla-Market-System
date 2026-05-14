using Microsoft.AspNetCore.Mvc;
using MarketSystemAPI.DTOs.Productos;
using MarketSystemAPI.Services;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _service;

    public ProductoController(ProductoService service)
    {
        _service = service;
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
}
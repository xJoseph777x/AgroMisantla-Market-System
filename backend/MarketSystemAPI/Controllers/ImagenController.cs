using MarketSystemAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketSystemAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ImagenController : ControllerBase
{
    private readonly AzureStorageService _storageService;

    public ImagenController(AzureStorageService storageService)
    {
        _storageService = storageService;
    }

    // POST /api/Imagen/subir
    [HttpPost("subir")]
    public async Task<IActionResult> SubirImagen(IFormFile archivo)
    {
        if (archivo == null || archivo.Length == 0)
            return BadRequest(new { mensaje = "No se recibió ningún archivo" });

        var url = await _storageService.SubirImagenAsync(archivo);

        if (url == null)
            return BadRequest(new { mensaje = "Error al subir imagen. Verifica que sea jpg/jpeg/png/webp y menor a 5MB" });

        return Ok(new { url });
    }

    // DELETE /api/Imagen/eliminar
    [HttpDelete("eliminar")]
    public async Task<IActionResult> EliminarImagen([FromQuery] string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return BadRequest(new { mensaje = "URL requerida" });

        var exito = await _storageService.EliminarImagenAsync(url);

        if (!exito)
            return BadRequest(new { mensaje = "Error al eliminar imagen" });

        return Ok(new { mensaje = "Imagen eliminada correctamente" });
    }
}
using System.ComponentModel.DataAnnotations;

namespace MarketSystemAPI.Models;

public class TipoTelefono
{
    public int IdTipoTelefono { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    // Navegación
    public List<Telefono> Telefonos { get; set; } = new();
}
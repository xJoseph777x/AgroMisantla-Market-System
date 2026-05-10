namespace MarketSystemAPI.DTOs.Web;

// Usado tanto para crear como para editar una categoria
public class CategoriaFormWeb
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

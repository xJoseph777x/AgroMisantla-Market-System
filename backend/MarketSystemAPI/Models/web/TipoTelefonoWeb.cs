namespace MarketSystemAPI.Models.Web;

// Catalogo de tipos de telefono: celular, casa, oficina, otro
public class TipoTelefonoWeb
{
    public int IdTipoTelefono { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    // Navegacion
    public ICollection<TelefonoWeb> Telefonos { get; set; } = new List<TelefonoWeb>();
}

namespace MarketSystemAPI.DTOs.Web;

// Usado tanto para crear como para editar un agricultor
public class AgricultorCrearWeb
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    // celular | casa | oficina | otro
    public string TipoTelefono { get; set; } = "celular";
    public string Municipio { get; set; } = string.Empty;
    public string? Ciudad { get; set; }
    public string? Descripcion { get; set; }
    public bool Verificado { get; set; }
}

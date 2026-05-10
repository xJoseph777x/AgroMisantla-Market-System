namespace MarketSystemAPI.DTOs.Web;

public class AgricultorDetalleWeb
{
    public int IdVendedor { get; set; }
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string TipoTelefono { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Verificado { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}

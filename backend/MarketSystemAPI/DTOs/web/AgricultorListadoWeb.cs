namespace MarketSystemAPI.DTOs.Web;

public class AgricultorListadoWeb
{
    public int IdVendedor { get; set; }
    public int IdPersona { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string TipoTelefono { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public bool Verificado { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}

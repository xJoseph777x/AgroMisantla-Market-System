namespace MarketSystemAPI.DTOs.Reportes;

public class CrearReporteClienteDTO
{
    public int ClienteId { get; set; }
    public int ReportadoPorId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
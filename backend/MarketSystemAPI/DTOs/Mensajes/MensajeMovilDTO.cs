namespace MarketSystemAPI.DTOs.Mensajes;

public class MensajeMovilDTO
{
    public int IdMensaje { get; set; }
    public int RemitenteId { get; set; }
    public string RemitenteNombre { get; set; } = string.Empty;
    public int RemitenteRol { get; set; }
    public int DestinatarioId { get; set; }
    public string DestinatarioNombre { get; set; } = string.Empty;
    public int DestinatarioRol { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public bool Leido { get; set; }
    public DateTime FechaEnvio { get; set; }
}

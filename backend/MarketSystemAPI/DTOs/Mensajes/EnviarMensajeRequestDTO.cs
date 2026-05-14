namespace MarketSystemAPI.DTOs.Mensajes;

public class EnviarMensajeRequestDTO
{
    public int RemitenteId { get; set; }
    public int DestinatarioId { get; set; }
    public string Contenido { get; set; } = string.Empty;
}
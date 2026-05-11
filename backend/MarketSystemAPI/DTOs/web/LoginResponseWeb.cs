namespace MarketSystemAPI.DTOs.Web;

public class LoginResponseWeb
{
    public string Token { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
}

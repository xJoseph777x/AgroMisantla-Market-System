namespace MarketSystemAPI.DTOs.Auth;

public class LoginResponseDTO
{
    public string Token { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int IdUsuario { get; set; }  // NUEVO - ID del usuario
}
//Arreglado
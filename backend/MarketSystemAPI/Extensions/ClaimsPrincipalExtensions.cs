using System.Security.Claims;

namespace MarketSystemAPI.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id del usuario autenticado (claim NameIdentifier del JWT); 0 si no existe.</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var valor = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }
}

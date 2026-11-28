using System.Security.Claims;

namespace VolkminianosAPI.Extensions;

public static class ClaimsPrincipalExtensions {
    // O id do usuário logado vem do token JWT (claim NameIdentifier, gravada no login).
    // Nunca confie num id vindo da URL/body para dizer "quem é o usuário".
    public static int ObterUsuarioId(this ClaimsPrincipal user) {
        string? valor = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out int id)
            ? id
            : throw new UnauthorizedAccessException("Token sem identificador de usuário.");
    }
}

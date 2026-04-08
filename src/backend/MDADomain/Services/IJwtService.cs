using MDADomain.Dtos;
using MDADomain.Entities;

namespace MDADomain.Services;

public interface IJwtService
{
    /// <summary>
    /// Récupère l'ID de l'utilisateur courant à partir du token JWT
    /// </summary>
    long GetCurrentUserId();

    /// <summary>
    /// Indique si l'utilisateur courant possède les droits administrateur à partir du token JWT
    /// </summary>
    bool GetCurrentUserIsAdmin();

    /// <summary>
    /// Génère une session utilisateur en créant un token JWT contenant les informations de l'utilisateur
    /// </summary>
    AuthResponseDto GenerateUserSession(User user);
}

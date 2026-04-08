using System.Security.Claims;

namespace MDADomain.Services;

public interface IAuthorizationService
{
    /// <summary>
    /// Permet de vérifier si l'utilisateur est autorisé à accéder à une ressource.
    /// </summary>
    /// <param name="user">Le principal de l'utilisateur.</param>
    /// <returns>Retourne true si l'utilisateur est authentifié, sinon false.</returns>
    bool CheckAuthorization(ClaimsPrincipal user);
}

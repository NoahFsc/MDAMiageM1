using System.Security.Claims;
using MDADomain.Services;

namespace MDARestAPI.Services;

public class AuthorizationService : IAuthorizationService
{
    public bool CheckAuthorization(ClaimsPrincipal user)
    {
        return user.Identity?.IsAuthenticated ?? false;
    }
}

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Services;
using Microsoft.IdentityModel.Tokens;

namespace MDARestAPI.Services;

public class JwtService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration) : IJwtService
{
    public long GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User.FindFirst("userId")
                          ?? throw new UnauthorizedAccessException("Utilisateur non authentifié.");

        return long.Parse(userIdClaim.Value);
    }

    public bool GetCurrentUserIsAdmin()
    {
        var isAdminClaim = httpContextAccessor.HttpContext?.User.FindFirst("isAdmin");
        return isAdminClaim != null && bool.Parse(isAdminClaim.Value);
    }

    public AuthResponseDto GenerateUserSession(User user)
    {
        List<Claim> authClaims =
        [
            new(JwtRegisteredClaimNames.Name, user.Username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("userId", user.Id.ToString()),
            new("isAdmin", user.IsAdmin.ToString().ToLower())
        ];

        var expirationTime = DateTime.Now.AddMinutes(double.Parse(configuration["Jwt:ExpiryMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            claims: authClaims,
            expires: expirationTime,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                SecurityAlgorithms.HmacSha256)
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expirationTime
        };
    }
}

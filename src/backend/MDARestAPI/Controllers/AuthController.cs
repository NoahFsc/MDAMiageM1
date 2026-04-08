using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.UserUseCases;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    IGeoCodingService geoCodingService,
    IEmailService emailService,
    IConfiguration configuration) : ControllerBase
{
    /// <summary>
    /// Créer un compte utilisateur
    /// </summary>
    /// <param name="dto">Données d'inscription (email, username, mot de passe, adresse, etc.)</param>
    /// <returns>Identifiant, username et email du compte créé</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(409)]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
    {
        try
        {
            var uc = new RegisterUserUseCase(repositoryFactory, geoCodingService, emailService);
            var user = await uc.ExecuteAsync(dto);
            return Created($"api/users/{user.Id}", new { user.Id, user.Username, user.Email });
        }
        catch (Exception e) when (e is DuplicateEmailException or DuplicateUsernameException)
        {
            return Conflict(new { message = e.Message });
        }
    }

    /// <summary>
    /// Authentifier un utilisateur et obtenir un token JWT
    /// </summary>
    /// <param name="dto">Email et mot de passe</param>
    /// <returns>Token JWT à utiliser dans le header Authorization : Bearer &lt;token&gt;</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
    {
        try
        {
            var uc = new LoginUserUseCase(repositoryFactory);
            var user = await uc.ExecuteAsync(dto);
            return Ok(jwtService.GenerateUserSession(user));
        }
        catch (InvalidCredentialsException e)
        {
            return Unauthorized(new { message = e.Message });
        }
        catch (UserBlockedException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Envoie un email de réinitialisation du mot de passe.
    /// </summary>
    /// <param name="dto">Email du compte pour lequel réinitialiser le mot de passe</param>
    /// <returns>Message de confirmation (envoyé même si l'email n'existe pas)</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> SendResetLink([FromBody] SendResetLinkDto dto)
    {
        try
        {
            var frontendUrl = configuration["CORS_ALLOWED_ORIGINS"] ?? "http://localhost:10002";
            var uc = new SendResetLinkUseCase(repositoryFactory, emailService);
            await uc.ExecuteAsync(dto, frontendUrl);
            return Ok(new { message = "Un email de réinitialisation a été envoyé à votre adresse si elle existe." });
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidCredentialsException)
        {
            return Unauthorized(new { message = "Invalid current password" });
        }
    }

    /// <summary>
    /// Réinitialise le mot de passe via le token reçu par email.
    /// </summary>
    /// <param name="dto">Email, token de réinitialisation et nouveau mot de passe</param>
    /// <returns>Message de confirmation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [HttpPut("update-password")]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto dto)
    {
        try
        {
            var uc = new UpdatePasswordUseCase(repositoryFactory);
            await uc.ExecuteAsync(dto);
            return Ok(new { message = "Mot de passe mis à jour avec succès." });
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidTokenException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }
}

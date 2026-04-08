using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.DocumentUseCases;
using MDADomain.UseCases.UserUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

/// <summary>Données du formulaire d'upload de document</summary>
public class UploadDocumentRequest
{
    /// <summary>Type de document : IDENTITY_CARD ou PROOF_OF_ADDRESS</summary>
    public required DocumentType Type { get; init; }
    /// <summary>Fichier à uploader (PDF, JPEG ou PNG)</summary>
    public required IFormFile File { get; init; }
}

[Route("api/users")]
[ApiController]
[Authorize]
public class UserController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    IGeoCodingService geoCodingService,
    IEmailService emailService,
    IFileService fileService) : ControllerBase
{
    private static DocumentResponseDto MapToDto(MDADomain.Entities.Document d) => new()
    {
        Id = d.Id,
        UserId = d.UserId,
        Url = d.Url,
        Type = d.Type,
        Status = d.Status,
        UploadedAt = d.UploadedAt,
        RejectionReason = d.RejectionReason
    };

    /// <summary>
    /// Récupérer les informations de son compte utilisateur.
    /// </summary>
    /// <returns>Données complètes du compte : informations personnelles, adresse, statut, avatar</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new GetUserAccountUseCase(repositoryFactory);
            var account = await uc.ExecuteAsync(userId);
            return Ok(account);
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UserBlockedException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Mettre à jour les informations de son compte utilisateur.
    /// </summary>
    /// <param name="dto">Champs à modifier : prénom, nom, téléphone, adresse, username, etc.</param>
    /// <returns>Compte mis à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserDto dto)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new UpdateUserUseCase(repositoryFactory, geoCodingService);
            var user = await uc.ExecuteAsync(userId, dto, jwtService.GetCurrentUserIsAdmin());
            return Ok(new UserAccountDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone,
                Street = user.Street,
                City = user.City,
                PostalCode = user.PostalCode,
                Status = user.Status,
                AvatarPhotoUrl = user.AvatarPhoto?.Url,
                Longitude = user.Longitude,
                Latitude = user.Latitude
            });
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

    /// <summary>
    /// Supprimer son compte utilisateur. Nécessite de fournir son mot de passe pour confirmer la suppression du compte.
    /// </summary>
    /// <param name="dto">Mot de passe actuel pour confirmation</param>
    /// <returns>Aucun contenu en cas de succès</returns>
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe([FromBody] DeleteUserDto dto)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new DeleteUserUseCase(repositoryFactory);
            await uc.ExecuteAsync(userId, dto, isAdmin: false);
            return NoContent();
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidCredentialsException)
        {
            return Unauthorized(new { message = "Invalid password" });
        }
    }

    /// <summary>
    /// Modifier un utilisateur par son id.
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur à modifier</param>
    /// <param name="dto">Champs à modifier</param>
    /// <returns>Compte mis à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateUser([FromRoute] long id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            var uc = new UpdateUserUseCase(repositoryFactory, geoCodingService, emailService);
            var user = await uc.ExecuteAsync(id, dto, jwtService.GetCurrentUserIsAdmin());
            return Ok(new UserAccountDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone,
                Street = user.Street,
                City = user.City,
                PostalCode = user.PostalCode,
                Status = user.Status,
                AvatarPhotoUrl = user.AvatarPhoto?.Url,
                Longitude = user.Longitude,
                Latitude = user.Latitude
            });
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

    /// <summary>
    /// Supprimer/Bannir un utilisateur par son id.
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur à supprimer ou bannir</param>
    /// <param name="dto">Données de confirmation (utilisées selon le contexte admin ou utilisateur)</param>
    /// <returns>Aucun contenu en cas de succès</returns>
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteUser([FromRoute] long id, [FromBody] DeleteUserDto dto)
    {
        try
        {
            var uc = new DeleteUserUseCase(repositoryFactory, emailService);
            await uc.ExecuteAsync(id, dto, jwtService.GetCurrentUserIsAdmin());
            return NoContent();
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidCredentialsException)
        {
            return Unauthorized(new { message = "Invalid password" });
        }
    }

    /// <summary>
    /// Récuperer les informations d'un utilisateur par son id
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur</param>
    /// <returns>Profil public de l'utilisateur (ou profil complet si admin)</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById([FromRoute] long id)
    {
        try
        {
            var uc = new GetUserByIdUseCase(repositoryFactory);
            var user = await uc.ExecuteAsync(id, jwtService.GetCurrentUserIsAdmin());
            return Ok(user);
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (Exception e) when (e is UnauthorizedAccessException or UserBlockedException)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer les documents d'un utilisateur par son id (admin)
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur</param>
    /// <returns>Liste des documents soumis avec leur statut (PENDING, APPROVED, REJECTED)</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("{id}/documents")]
    public async Task<IActionResult> GetUserDocumentsById([FromRoute] long id)
    {
        try
        {
            var uc = new GetUserDocumentsUseCase(repositoryFactory);
            var documents = await uc.ExecuteAsync(id);

            return Ok(documents.Select(MapToDto));
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

    /// <summary>
    /// Uploader un document (pièce d'identité, justificatif de domicile, etc.)
    /// </summary>
    /// <param name="request">Type de document et fichier à uploader</param>
    /// <returns>Document créé en statut PENDING, en attente de validation par un admin</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [HttpPost("me/documents")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentRequest request)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new CreateDocumentUseCase(repositoryFactory, fileService);
            var document = await uc.ExecuteAsync(userId, request.File, new CreateDocumentDto { Type = request.Type });

            return CreatedAtAction(nameof(GetMyDocuments), null, MapToDto(document));
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidDocumentFileException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer ses propres documents
    /// </summary>
    /// <returns>Liste des documents soumis avec leur statut et raison de rejet éventuelle</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("me/documents")]
    public async Task<IActionResult> GetMyDocuments()
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new GetUserDocumentsUseCase(repositoryFactory);
            var documents = await uc.ExecuteAsync(userId);

            return Ok(documents.Select(MapToDto));
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }
}

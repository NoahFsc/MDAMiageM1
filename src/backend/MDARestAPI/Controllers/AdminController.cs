using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Services;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.UseCases.UserUseCases;
using MDADomain.UseCases.AdminUseCases;
using MDADomain.UseCases.ListingUseCases;
using MDADomain.UseCases.DocumentUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController(IRepositoryFactory repositoryFactory, IJwtService jwtService, IEmailService emailService, IImageService imageService, IWebHostEnvironment env) : ControllerBase
{

    /// <summary>
    /// Lister les utilisateurs (admin)
    /// </summary>
    /// <param name="q">Terme de recherche (nom, email, username)</param>
    /// <param name="page">Numéro de page (défaut : 1)</param>
    /// <param name="pageSize">Nombre de résultats par page (défaut : 12)</param>
    /// <returns>Liste paginée des utilisateurs</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
            if (admin == null)
                return Unauthorized();

            var filter = new UserFilterDto { Query = q, Page = page, PageSize = pageSize };
            var uc = new GetAllUsersUseCase(repositoryFactory);
            var result = await uc.ExecuteAsync(filter);
            return Ok(result);
        }
        catch (InvalidUserFilterException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la récupération des utilisateurs.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Statistiques du tableau de bord (admin)
    /// </summary>
    /// <returns>Statistiques globales : nombre d'utilisateurs, d'annonces actives, de réservations, etc.</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats()
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new GetDashboardStatsUseCase(repositoryFactory);

            var stats = await uc.ExecuteAsync(adminId);
            return Ok(stats);
        }
        catch (Exception e) when (e is UserNotFoundException or UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la récupération des statistiques.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Lister toutes les annonces (admin)
    /// </summary>
    /// <returns>Liste complète des annonces, tous statuts confondus</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [HttpGet("listings")]
    public async Task<IActionResult> GetListings()
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
            if (admin == null)
                return Unauthorized();

            var uc = new GetAllListingsUseCase(repositoryFactory);
            var result = await uc.ExecuteAsync();
            return Ok(result);
        }
        catch (Exception e) when (e is UserNotFoundException or UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la récupération des annonces.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Supprimer une annonce (admin) — envoie un email de notification au propriétaire
    /// </summary>
    /// <param name="id">Identifiant de l'annonce à supprimer</param>
    /// <param name="reason">Raison de la suppression (envoyée par email au propriétaire)</param>
    /// <returns>Message de confirmation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [HttpDelete("listings/{id}")]
    public async Task<IActionResult> DeleteListingByAdmin([FromRoute] long id, [FromQuery] string? reason)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var listingToDelete = await repositoryFactory.ListingRepository().FindAsync(id);

            var uc = new DeleteListingUseCase(repositoryFactory, imageService);
            await uc.ExecuteAsync(id, adminId, isAdmin: true);

            if (listingToDelete != null)
            {
                var emailUc = new SendListingAdminActionEmailUseCase(repositoryFactory, emailService);
                await emailUc.ExecuteAsync(listingToDelete, ListingAdminAction.DELETED, reason);
            }

            return Ok(new { message = "Annonce supprimée avec succès" });
        }
        catch (Exception e) when (e is UserNotFoundException or UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ListingNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la suppression de l'annonce.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Lister tous les avis (admin)
    /// </summary>
    /// <param name="query">Terme de recherche (commentaire, nom de l'emprunteur ou du propriétaire)</param>
    /// <param name="page">Numéro de page (défaut : 1)</param>
    /// <param name="pageSize">Nombre de résultats par page (défaut : 12)</param>
    /// <returns>Liste paginée des avis</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [HttpGet("reviews")]
    public async Task<IActionResult> GetReviews(
        [FromQuery] string? query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
            if (admin == null)
                return Unauthorized();

            var filter = new ReviewFilterDto { Query = query, Page = page, PageSize = pageSize };
            var uc = new GetAllReviewsUseCase(repositoryFactory);
            var result = await uc.ExecuteAsync(filter);
            return Ok(result);
        }
        catch (InvalidUserFilterException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la récupération des avis.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Supprimer un avis (admin)
    /// </summary>
    /// <param name="bookingId">Identifiant de la réservation dont l'avis doit être supprimé</param>
    /// <param name="reason">Raison de la suppression</param>
    /// <returns>Message de confirmation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [HttpDelete("reviews/{bookingId}")]
    public async Task<IActionResult> DeleteReviewByAdmin([FromRoute] long bookingId, [FromQuery] string? reason)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new DeleteReviewByAdminUseCase(repositoryFactory);

            await uc.ExecuteAsync(adminId, bookingId, reason ?? string.Empty);
            return Ok(new { message = "Review supprimée avec succès" });
        }
        catch (Exception e) when (e is UserNotFoundException or UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (BookingNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (BookingNotReviewedException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Une erreur est survenue lors de la suppression de l'avis.", Details = ex.Message });
        }
    }

    /// <summary>
    /// Valider un document (admin)
    /// </summary>
    /// <param name="documentId">Identifiant du document à valider</param>
    /// <returns>Document mis à jour avec le statut APPROVED</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpPatch("documents/{documentId}/validate")]
    public async Task<IActionResult> ValidateDocument([FromRoute] long documentId)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new ValidateDocumentUseCase(repositoryFactory, emailService);
            var document = await uc.ExecuteAsync(adminId, documentId);

            return Ok(MapToDto(document));
        }
        catch (Exception e) when (e is UserNotFoundException or DocumentNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (DocumentAlreadyApprovedException e)
        {
            return Conflict(new { message = e.Message });
        }
    }

    /// <summary>
    /// Rejeter un document avec une raison (admin)
    /// </summary>
    /// <param name="documentId">Identifiant du document à rejeter</param>
    /// <param name="dto">Corps contenant la raison du rejet</param>
    /// <returns>Document mis à jour avec le statut REJECTED</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpPatch("documents/{documentId}/reject")]
    public async Task<IActionResult> RejectDocument([FromRoute] long documentId, [FromBody] RejectDocumentDto dto)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new RejectDocumentUseCase(repositoryFactory, emailService);
            var document = await uc.ExecuteAsync(adminId, documentId, dto);

            return Ok(MapToDto(document));
        }
        catch (Exception e) when (e is UserNotFoundException or DocumentNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (DocumentAlreadyRejectedException e)
        {
            return Conflict(new { message = e.Message });
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }
    
    /// <summary>
    /// Créer une nouvelle catégorie (admin)
    /// </summary>
    /// <param name="dto">Corps contenant le libellé de la catégorie</param>
    /// <returns>Catégorie créée</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(409)]
    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryRequestDto dto)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new CreateCategoryByAdminUseCase(repositoryFactory);
            var category = await uc.ExecuteAsync(adminId, dto.Label);
            return Ok(MapCategoryToDto(category));
        }
        catch (UserNotFoundException)
        {
            return Unauthorized();
        }
        catch (InvalidCategoryLabelException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (DuplicateCategoryLabelException e)
        {
            return Conflict(new { message = e.Message });
        }
    }

    /// <summary>
    /// Mettre à jour une catégorie (admin)
    /// </summary>
    /// <param name="id">Identifiant de la catégorie à modifier</param>
    /// <param name="dto">Corps contenant le nouveau libellé</param>
    /// <returns>Catégorie mise à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory([FromRoute] long id, [FromBody] CategoryRequestDto dto)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new UpdateCategoryByAdminUseCase(repositoryFactory);
            var category = await uc.ExecuteAsync(adminId, id, dto.Label);
            return Ok(MapCategoryToDto(category));
        }
        catch (UserNotFoundException)
        {
            return Unauthorized();
        }
        catch (CategoryNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (InvalidCategoryLabelException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (DuplicateCategoryLabelException e)
        {
            return Conflict(new { message = e.Message });
        }
    }

    /// <summary>
    /// Supprimer une catégorie (admin)
    /// </summary>
    /// <param name="id">Identifiant de la catégorie à supprimer</param>
    /// <returns>Aucun contenu en cas de succès</returns>
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory([FromRoute] long id)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new DeleteCategoryByAdminUseCase(repositoryFactory);
            await uc.ExecuteAsync(adminId, id);
            return NoContent();
        }
        catch (UserNotFoundException)
        {
            return Unauthorized();
        }
        catch (CategoryNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (CategoryHasListingsException e)
        {
            return Conflict(new { message = e.Message });
        }
    }
    private static CategoryDto MapCategoryToDto(Category c) => new() { Id = c.Id, Label = c.Label };

    /// <summary>
    /// Télécharger le fichier d'un document (admin)
    /// </summary>
    /// <param name="documentId">Identifiant du document à télécharger</param>
    /// <returns>Fichier (PDF, JPEG ou PNG) en flux binaire</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [HttpGet("documents/{documentId}/download")]
    public async Task<IActionResult> DownloadDocument([FromRoute] long documentId)
    {
        try
        {
            var adminId = jwtService.GetCurrentUserId();
            var uc = new GetDocumentUseCase(repositoryFactory);
            var document = await uc.ExecuteAsync(adminId, documentId);

            var fullPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, document.Url));
            var allowedRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "uploads", "documents"));
            if (!fullPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Chemin de fichier invalide." });

            if (!System.IO.File.Exists(fullPath))
                return NotFound(new { message = "Fichier introuvable sur le serveur." });

            var ext = Path.GetExtension(fullPath).ToLowerInvariant();
            var contentType = ext switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(stream, contentType);
        }
        catch (Exception e) when (e is UserNotFoundException or UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (DocumentNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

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
}

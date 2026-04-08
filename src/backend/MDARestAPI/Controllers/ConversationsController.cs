using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Services;
using MDADomain.UseCases.ConversationUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConversationsController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    ILogger<ConversationsController> logger) : ControllerBase
{
    /// <summary>
    /// Créer une nouvelle conversation
    /// </summary>
    /// <param name="dto">Identifiant de l'annonce pour laquelle ouvrir une conversation</param>
    /// <returns>Conversation créée avec les informations du propriétaire et de l'emprunteur</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    [HttpPost]
    public async Task<IActionResult> CreateConversation([FromBody] CreateConversationDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            logger.LogInformation("User {UserId} creating conversation for listing {ListingId}", currentUserId, dto.ListingId);

            var uc = new CreateConversationUseCase(repositoryFactory);
            var createdConversation = await uc.ExecuteAsync(currentUserId, dto);

            return CreatedAtAction(nameof(GetConversation), new { id = createdConversation.Id }, MapToDto(createdConversation));
        }
        catch (DuplicateConversationException e)
        {
            return Conflict(new { message = e.Message });
        }
        catch (SelfConversationException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating conversation");
            return StatusCode(500, new { message = "Une erreur est survenue lors de la création de la conversation." });
        }
    }

    /// <summary>
    /// Obtenir une conversation par son ID
    /// </summary>
    /// <param name="id">Identifiant de la conversation</param>
    /// <returns>Détails de la conversation avec l'annonce, le propriétaire et l'emprunteur</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetConversation(long id)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetConversationUseCase(repositoryFactory);
            var conversation = await uc.ExecuteAsync(id, currentUserId);

            return Ok(MapToDto(conversation));
        }
        catch (ConversationNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedConversationAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting conversation {ConversationId}", id);
            return StatusCode(500, new { message = "Une erreur est survenue lors de la récupération de la conversation." });
        }
    }

    /// <summary>
    /// Obtenir toutes les conversations de l'utilisateur connecté
    /// </summary>
    /// <returns>Liste des conversations triées par date de dernière activité</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("user/me")]
    public async Task<IActionResult> GetMyConversations()
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetMyConversationsUseCase(repositoryFactory);
            var conversations = await uc.ExecuteAsync(currentUserId);

            var conversationDtos = conversations.Select(MapToDto);

            return Ok(conversationDtos);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtenir les conversations liées à une annonce
    /// </summary>
    /// <param name="listingId">Identifiant de l'annonce</param>
    /// <returns>Liste des conversations pour cette annonce (réservé au propriétaire)</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("listing/{listingId}")]
    public async Task<IActionResult> GetConversationsByListing(long listingId)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetConversationsByListingUseCase(repositoryFactory);
            var conversations = await uc.ExecuteAsync(listingId, currentUserId);

            var conversationDtos = conversations.Select(MapToDto);

            return Ok(conversationDtos);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Mappe une entité Conversation vers un DTO
    /// </summary>
    private static ConversationDto MapToDto(Conversation conversation)
    {
        return new ConversationDto
        {
            Id = conversation.Id,
            Listing = new ConversationListingDto
            {
                Id = conversation.Listing.Id,
                Title = conversation.Listing.Title,
                Owner = new UserPublicDto
                {
                    Id = conversation.Listing.Owner.Id,
                    Username = conversation.Listing.Owner.Username,
                    FirstName = conversation.Listing.Owner.FirstName,
                    LastName = conversation.Listing.Owner.LastName,
                    AvatarPhotoUrl = conversation.Listing.Owner.AvatarPhoto?.Url,
                    Phone = conversation.Listing.Owner.Phone
                },
                PhotoUrl = conversation.Listing.Photos?.MinBy(p => p.Index)?.Url,
                OwnerCity = conversation.Listing.Owner.City,
                Status = conversation.Listing.Status.ToString()
            },
            Borrower = new UserPublicDto
            {
                Id = conversation.Borrower.Id,
                Username = conversation.Borrower.Username,
                FirstName = conversation.Borrower.FirstName,
                LastName = conversation.Borrower.LastName,
                AvatarPhotoUrl = conversation.Borrower.AvatarPhoto?.Url,
                Phone = conversation.Borrower.Phone
            },
            CreatedAt = conversation.CreatedAt,
            UpdatedAt = conversation.UpdatedAt
        };
    }
}

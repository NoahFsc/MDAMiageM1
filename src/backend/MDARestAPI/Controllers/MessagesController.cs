using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.MessageExceptions;
using MDADomain.Services;
using MDADomain.UseCases.MessageUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    ILogger<MessagesController> logger) : ControllerBase
{
    /// <summary>
    /// Envoyer un message dans une conversation
    /// </summary>
    /// <param name="dto">Identifiant de la conversation et contenu du message</param>
    /// <returns>Message créé</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] CreateMessageDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new CreateMessageUseCase(repositoryFactory);
            var createdMessage = await uc.ExecuteAsync(currentUserId, dto);

            var messageDto = new MessageDto
            {
                Id = createdMessage.Id,
                ConversationId = createdMessage.ConversationId,
                SenderId = createdMessage.SenderId,
                Content = createdMessage.Content,
                CreatedAt = createdMessage.CreatedAt,
                IsRead = createdMessage.IsRead,
                BookingId = createdMessage.BookingId
            };

            return CreatedAtAction(nameof(GetMessagesByConversation), new { conversationId = messageDto.ConversationId }, messageDto);
        }
        catch (EmptyMessageContentException e)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (SenderNotInConversationException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (ConversationNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error sending message");
            return StatusCode(500, new { message = "Une erreur est survenue lors de l'envoi du message." });
        }
    }

    /// <summary>
    /// Obtenir tous les messages d'une conversation
    /// </summary>
    /// <param name="conversationId">Identifiant de la conversation</param>
    /// <returns>Liste des messages triés chronologiquement</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("conversation/{conversationId}")]
    public async Task<IActionResult> GetMessagesByConversation(long conversationId)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetMessagesByConversationUseCase(repositoryFactory);
            var messages = await uc.ExecuteAsync(conversationId, currentUserId);

            var messageDtos = messages.Select(m => new MessageDto
            {
                Id = m.Id,
                ConversationId = m.ConversationId,
                SenderId = m.SenderId,
                Content = m.Content,
                CreatedAt = m.CreatedAt,
                IsRead = m.IsRead,
                BookingId = m.BookingId
            });

            return Ok(messageDtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting messages for conversation {ConversationId}", conversationId);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Marquer tous les messages d'une conversation comme lus
    /// </summary>
    /// <param name="conversationId">Identifiant de la conversation</param>
    /// <returns>Nombre de messages marqués comme lus</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpPut("conversation/{conversationId}/mark-as-read")]
    public async Task<IActionResult> MarkConversationAsRead(long conversationId)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new MarkConversationAsReadUseCase(repositoryFactory);
            var markedCount = await uc.ExecuteAsync(conversationId, currentUserId);

            return Ok(new { markedCount });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error marking conversation {ConversationId} as read", conversationId);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtenir le nombre de messages non lus de toutes les conversations de l'utilisateur connecté
    /// </summary>
    /// <returns>Nombre total de messages non lus</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetAllUnreadCount()
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetUnreadCountUseCase(repositoryFactory);
            var unreadCount = await uc.ExecuteAsync(currentUserId);

            return Ok(new { unreadCount });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting unread message count");
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtenir le nombre de messages non lus d'une conversation spécifique
    /// </summary>
    /// <param name="conversationId">Identifiant de la conversation</param>
    /// <returns>Nombre de messages non lus dans cette conversation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("conversation/{conversationId}/unread-count")]
    public async Task<IActionResult> GetConversationUnreadCount(long conversationId)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetUnreadCountUseCase(repositoryFactory);
            var unreadCount = await uc.ExecuteAsync(currentUserId, conversationId);

            return Ok(new { unreadCount });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

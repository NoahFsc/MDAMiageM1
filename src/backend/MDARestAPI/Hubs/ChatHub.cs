using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.UseCases.ConversationUseCases;
using MDADomain.UseCases.MessageUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MDARestAPI.Hubs;

/// <summary>
/// Hub SignalR pour la gestion du chat en temps réel
/// </summary>
[Authorize]
public class ChatHub(IRepositoryFactory repositoryFactory) : Hub
{
    /// <summary>
    /// Rejoindre un groupe de conversation
    /// </summary>
    /// <param name="conversationId">ID de la conversation à rejoindre</param>
    public async Task JoinGroup(string conversationId)
    {
        // Vérification d'authentification
        var userId = Context.User?.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            await Clients.Caller.SendAsync("Error", "Utilisateur non authentifié");
            return;
        }

        // Vérification que la conversation existe et que l'utilisateur y a accès
        if (!long.TryParse(conversationId, out long convId))
        {
            await Clients.Caller.SendAsync("Error", "Format d'ID de conversation invalide");
            return;
        }

        try
        {
            var uc = new GetConversationUseCase(repositoryFactory);
            await uc.ExecuteAsync(convId, long.Parse(userId));
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Envoyer un message dans une conversation
    /// </summary>
    /// <param name="conversationId">ID de la conversation</param>
    /// <param name="content">Contenu du message</param>
    public async Task SendMessage(long conversationId, string content)
    {
        var userId = Context.User?.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            await Clients.Caller.SendAsync("Error", "Utilisateur non authentifié");
            return;
        }

        try
        {
            var uc = new CreateMessageUseCase(repositoryFactory);
            var createdMessage = await uc.ExecuteAsync(long.Parse(userId), new CreateMessageDto
            {
                ConversationId = conversationId,
                Content = content
            });

            var responseMsgDto = new MessageDto
            {
                Id = createdMessage.Id,
                ConversationId = createdMessage.ConversationId,
                SenderId = createdMessage.SenderId,
                Content = createdMessage.Content,
                CreatedAt = createdMessage.CreatedAt,
                IsRead = createdMessage.IsRead,
                BookingId = createdMessage.BookingId
            };

            await Clients.Group(conversationId.ToString()).SendAsync("ReceiveMessage", responseMsgDto);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }
}

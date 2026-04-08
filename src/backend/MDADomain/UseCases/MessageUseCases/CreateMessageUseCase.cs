using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.MessageExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.MessageUseCases;

public class CreateMessageUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Message> ExecuteAsync(long senderId, CreateMessageDto dto)
    {
        var conversation = await repositoryFactory.ConversationRepository().FindAsync(dto.ConversationId);
        var sender = await repositoryFactory.UserRepository().FindAsync(senderId);

        await CheckBusinessRulesAsync(conversation, sender, dto.ConversationId, senderId, dto.Content);

        // Créer un nouvel objet Message avec uniquement les IDs pour éviter les insertions en cascade
        // Les propriétés de navigation seront chargées par Entity Framework
        var message = new Message
        {
            ConversationId = dto.ConversationId,
            Conversation = conversation!,
            SenderId = senderId,
            Sender = sender!,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        IMessageRepository messageRepository = repositoryFactory.MessageRepository();
        Message createdMessage = await messageRepository.CreateAsync(message);

        // Mettre à jour la conversation avec la date du dernier message
        conversation!.UpdatedAt = DateTime.UtcNow;
        await repositoryFactory.ConversationRepository().UpdateAsync(conversation);

        await repositoryFactory.SaveChangesAsync();
        return createdMessage;
    }

    private async Task CheckBusinessRulesAsync(Conversation? conversation, User? sender, long conversationId, long senderId, string content)
    {
        if (conversation == null)
        {
            throw new ConversationNotFoundException();
        }

        if (senderId <= 0 || sender == null)
        {
            throw new UserNotFoundException($"L'expéditeur avec l'ID {senderId} n'existe pas.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new EmptyMessageContentException();
        }

        bool isSenderInConversation = conversation.BorrowerId == senderId ||
                                       conversation.Listing.OwnerId == senderId;
        if (!isSenderInConversation)
        {
            throw new SenderNotInConversationException($"L'utilisateur {senderId} ne fait pas partie de la conversation {conversationId}.");
        }

        await Task.CompletedTask;
    }
}

using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.MessageUseCases;

public class GetUnreadCountUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<int> ExecuteAsync(long userId, long? conversationId = null)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        Conversation? conversation = null;

        if (conversationId.HasValue)
        {
            conversation = await repositoryFactory.ConversationRepository().FindAsync(conversationId.Value);
        }

        await CheckBusinessRulesAsync(user, conversation, userId, conversationId);

        var messageRepository = repositoryFactory.MessageRepository();

        if (conversationId.HasValue)
        {
            // Compter les messages non lus d'une conversation spécifique
            var unreadMessages = await messageRepository
                .FindByConditionAsync(m => m.ConversationId == conversationId.Value && 
                                          !m.IsRead && 
                                          m.SenderId != userId);
            return unreadMessages.Count;
        }
        else
        {
            // Compter tous les messages non lus de toutes les conversations
            var conversationRepository = repositoryFactory.ConversationRepository();
            var conversations = await conversationRepository
                .FindByConditionAsync(c => c.BorrowerId == userId || c.Listing.OwnerId == userId);

            var conversationIds = conversations.Select(c => c.Id).ToList();

            var unreadMessages = await messageRepository
                .FindByConditionAsync(m => conversationIds.Contains(m.ConversationId) && 
                                          !m.IsRead && 
                                          m.SenderId != userId);
            return unreadMessages.Count;
        }
    }

    private async Task CheckBusinessRulesAsync(User? user, Conversation? conversation, long userId, long? conversationId)
    {
        if (user == null)
        {
            throw new UserNotFoundException();
        }

        if (conversationId.HasValue)
        {
            if (conversation == null)
            {
                throw new ConversationNotFoundException();
            }

            if (conversation.BorrowerId != userId && conversation.Listing.OwnerId != userId)
            {
                throw new UnauthorizedConversationAccessException();
            }
        }

        await Task.CompletedTask;
    }
}

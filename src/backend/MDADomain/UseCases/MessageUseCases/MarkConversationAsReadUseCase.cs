using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.MessageUseCases;

public class MarkConversationAsReadUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<int> ExecuteAsync(long conversationId, long userId)
    {
        var conversation = await repositoryFactory.ConversationRepository().FindAsync(conversationId);

        await CheckBusinessRulesAsync(conversation, userId);

        var messageRepository = repositoryFactory.MessageRepository();

        var unreadMessages = await messageRepository
            .FindByConditionAsync(m => m.ConversationId == conversationId && 
                                      !m.IsRead && 
                                      m.SenderId != userId);

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            await messageRepository.UpdateAsync(message);
        }

        await repositoryFactory.SaveChangesAsync();

        return unreadMessages.Count;
    }

    private async Task CheckBusinessRulesAsync(Conversation? conversation, long userId)
    {
        if (userId <= 0)
        {
            throw new UserNotFoundException();
        }

        if (conversation == null)
        {
            throw new ConversationNotFoundException();
        }

        if (conversation.BorrowerId != userId && conversation.Listing.OwnerId != userId)
        {
            throw new UnauthorizedConversationAccessException();
        }

        await Task.CompletedTask;
    }
}

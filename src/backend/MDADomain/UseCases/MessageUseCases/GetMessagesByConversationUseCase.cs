using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.MessageUseCases;

public class GetMessagesByConversationUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Message>> ExecuteAsync(long conversationId, long userId)
    {
        var conversation = await repositoryFactory.ConversationRepository().FindAsync(conversationId);

        await CheckBusinessRulesAsync(conversation, userId);

        var messageRepository = repositoryFactory.MessageRepository();
        var messages = await messageRepository
            .FindByConditionAsync(m => m.ConversationId == conversationId);

        return messages.OrderBy(m => m.CreatedAt).ToList();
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

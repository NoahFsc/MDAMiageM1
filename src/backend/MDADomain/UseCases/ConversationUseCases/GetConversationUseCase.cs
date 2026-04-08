using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.ConversationUseCases;

public class GetConversationUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Conversation> ExecuteAsync(long conversationId, long userId)
    {
        var conversationRepository = repositoryFactory.ConversationRepository();
        var conversation = await conversationRepository.FindAsync(conversationId);

        await CheckBusinessRulesAsync(conversation, conversationId, userId);

        return conversation!;
    }

    private async Task CheckBusinessRulesAsync(Conversation? conversation, long conversationId, long userId)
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

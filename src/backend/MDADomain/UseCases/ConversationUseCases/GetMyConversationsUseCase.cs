using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.ConversationUseCases;

public class GetMyConversationsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Conversation>> ExecuteAsync(long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        await CheckBusinessRulesAsync(user);

        var conversationRepository = repositoryFactory.ConversationRepository();
        var conversations = await conversationRepository
            .FindByConditionAsync(c => c.BorrowerId == userId || c.Listing.OwnerId == userId);

        return conversations.OrderByDescending(c => c.UpdatedAt).ToList();
    }

    private async Task CheckBusinessRulesAsync(User? user)
    {
        if (user == null)
        {
            throw new UserNotFoundException();
        }

        await Task.CompletedTask;
    }
}

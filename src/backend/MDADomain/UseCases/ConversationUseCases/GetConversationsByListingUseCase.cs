using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.ConversationUseCases;

public class GetConversationsByListingUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Conversation>> ExecuteAsync(long listingId, long userId)
    {
        var listing = await repositoryFactory.ListingRepository().FindAsync(listingId);
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        await CheckBusinessRulesAsync(listing, user);

        var conversationRepository = repositoryFactory.ConversationRepository();
        var conversations = await conversationRepository
            .FindByConditionAsync(c => c.ListingId == listingId && 
                                      (c.BorrowerId == userId || c.Listing.OwnerId == userId));

        return conversations.OrderByDescending(c => c.UpdatedAt).ToList();
    }

    private async Task CheckBusinessRulesAsync(Listing? listing, User? user)
    {
        if (listing == null)
        {
            throw new ListingNotFoundException();
        }

        if (user == null)
        {
            throw new UserNotFoundException();
        }

        await Task.CompletedTask;
    }
}

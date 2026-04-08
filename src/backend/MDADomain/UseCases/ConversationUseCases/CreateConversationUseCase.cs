using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.ConversationUseCases;

public class CreateConversationUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Conversation> ExecuteAsync(long borrowerId, CreateConversationDto dto)
    {
        var listing = await repositoryFactory.ListingRepository().FindAsync(dto.ListingId);
        var borrower = await repositoryFactory.UserRepository().FindAsync(borrowerId);
        var owner = listing != null ? await repositoryFactory.UserRepository().FindAsync(listing.OwnerId) : null;

        await CheckBusinessRulesAsync(listing, borrower, owner, dto.ListingId, borrowerId);

        var conversation = new Conversation
        {
            ListingId = dto.ListingId,
            Listing = listing!,
            BorrowerId = borrowerId,
            Borrower = borrower!,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Créer un nouvel objet Conversation avec uniquement les IDs pour éviter les insertions en cascade
        // Les propriétés de navigation seront chargées par Entity Framework
        var cleanConversation = new Conversation
        {
            Listing = null!,
            Borrower = null!,
            ListingId = conversation.ListingId,
            BorrowerId = conversation.BorrowerId,
            CreatedAt = conversation.CreatedAt,
            UpdatedAt = conversation.UpdatedAt
        };

        IConversationRepository conversationRepository = repositoryFactory.ConversationRepository();
        Conversation createdConversation = await conversationRepository.CreateAsync(cleanConversation);
        await repositoryFactory.SaveChangesAsync();
        return createdConversation;
    }

    private async Task CheckBusinessRulesAsync(Listing? listing, User? borrower, User? owner, long listingId, long borrowerId)
    {
        if (listing == null)
        {
            throw new ListingNotFoundException();
        }

        if (borrowerId <= 0 || borrower == null || owner == null)
        {
            throw new UserNotFoundException();
        }

        if (borrowerId == listing.OwnerId)
        {
            throw new SelfConversationException();
        }

        IConversationRepository conversationRepository = repositoryFactory.ConversationRepository();
        var existingConversations = await conversationRepository.FindByConditionAsync(c =>
            c.ListingId == listingId &&
            c.BorrowerId == borrowerId);

        if (existingConversations.Count != 0)
        {
            throw new DuplicateConversationException();
        }
    }
}

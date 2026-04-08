using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.BookingUseCases;

public class GetUserReviewsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Booking>> ExecuteAsync(long userId)
    {
        await CheckBusinessRulesAsync(userId);

        var conversationRepository = repositoryFactory.ConversationRepository();
        var conversations = await conversationRepository.FindByConditionAsync(c => c.Listing.OwnerId == userId);
        var conversationIds = conversations.Select(c => c.Id).ToList();

        if (!conversationIds.Any())
            return new List<Booking>();

        var messageRepository = repositoryFactory.MessageRepository();
        var messages = await messageRepository.FindByConditionAsync(m => m.BookingId.HasValue && conversationIds.Contains(m.ConversationId));

        var bookingIds = messages
            .Where(m => m.BookingId.HasValue)
            .Select(m => m.BookingId!.Value)
            .Distinct()
            .ToList();

        if (!bookingIds.Any())
            return new List<Booking>();

        var bookingRepository = repositoryFactory.BookingRepository();
        var bookings = await bookingRepository.FindByConditionAsync(b => bookingIds.Contains(b.Id) && b.Note != null);

        return bookings.OrderByDescending(b => b.ReviewDate ?? DateTime.MinValue).ToList();
    }

    private async Task CheckBusinessRulesAsync(long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        if (user == null)
        {
            throw new UserNotFoundException();
        }

        await Task.CompletedTask;
    }
}

using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.BookingUseCases;

public class AddBookingReviewUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Booking> ExecuteAsync(long bookingId, long userId, int note, string comment)
    {

        var booking = await repositoryFactory.BookingRepository().FindAsync(bookingId);

        await CheckBusinessRulesAsync(booking, userId, bookingId, note, comment);

        booking!.Note = note;
        booking.Comment = comment;
        booking.ReviewDate = DateTime.UtcNow;

        await repositoryFactory.BookingRepository().UpdateAsync(booking);
        await repositoryFactory.SaveChangesAsync();

        return booking;
    }

    private async Task CheckBusinessRulesAsync(Booking? booking, long userId, long bookingId, long note, string comment)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new BookingCommentEmptyException();
        }

        if (booking == null)
        {
            throw new BookingNotFoundException();
        }

        if (userId != booking.BorrowerId)
        {
            throw new UnauthorizedBookingAccessException();
        }

        if (note < 1 || note > 5)
        {
            throw new BookingNoteOutOfRangeException();
        }

        if (user == null)
        {
            throw new UserNotFoundException();
        }

        // Récupérer la conversation liée via le message contenant le booking
        var messages = await repositoryFactory.MessageRepository()
            .FindByConditionAsync(m => m.BookingId == bookingId);
        var message = messages.FirstOrDefault();
        Conversation? conversation = message != null
            ? await repositoryFactory.ConversationRepository().FindAsync(message.ConversationId)
            : null;

        if (conversation == null)
        {
            throw new ConversationNotFoundException();
        }

        bool isOwner = conversation.Listing.OwnerId == userId;
        bool isBorrower = conversation.BorrowerId == userId;

        if (!isOwner && !isBorrower)
        {
            throw new UnauthorizedBookingAccessException();
        }

        if (booking.Status != BookingStatus.FINISHED)
        {
            throw new BookingNotFinishedException();
        }

        if (booking.Note != null)
        {
            throw new BookingAlreadyReviewedException();
        }

        await Task.CompletedTask;
    }
}

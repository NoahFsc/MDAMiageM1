using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

public class DeleteReviewByAdminUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Booking> ExecuteAsync(long adminUserId, long bookingId, string reason)
    {
        var bookingRepository = repositoryFactory.BookingRepository();
        var booking = await bookingRepository.FindAsync(bookingId);

        await CheckBusinessRulesAsync(adminUserId, booking);

        booking!.Note = null;
        booking.Comment = null;
        booking.ReviewDate = null;
        booking.ReviewDeletionReason = reason;

        await bookingRepository.UpdateAsync(booking);
        await repositoryFactory.SaveChangesAsync();

        return booking;
    }

    private async Task CheckBusinessRulesAsync(long adminUserId, Booking? booking)
    {
        var adminUser = await repositoryFactory.UserRepository().FindAsync(adminUserId);
        if (adminUser == null)
            throw new UserNotFoundException();

        if (booking == null)
            throw new BookingNotFoundException();

        if (!booking.Note.HasValue && string.IsNullOrWhiteSpace(booking.Comment) && booking.ReviewDate == null)
            throw new BookingNotReviewedException();
    }
}

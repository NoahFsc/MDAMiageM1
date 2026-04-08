using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.BookingUseCases;

/// <summary>
/// Use case pour récupérer une réservation par son identifiant
/// </summary>
public class GetBookingByIdUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Booking> ExecuteAsync(long bookingId, long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var booking = await repositoryFactory.BookingRepository().FindAsync(bookingId);
        var listing = booking != null
            ? await repositoryFactory.ListingRepository().FindAsync(booking.ListingId)
            : null;

        CheckBusinessRules(user, userId, booking, listing);

        return booking!;
    }

    private static void CheckBusinessRules(User? user, long userId, Booking? booking, Listing? listing)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (booking == null)
            throw new BookingNotFoundException();

        if (booking.BorrowerId != userId && (listing == null || listing.OwnerId != userId))
            throw new UnauthorizedBookingAccessException();
    }
}

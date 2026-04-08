using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.BookingUseCases;

/// <summary>
/// Use case pour récupérer les photos associées à une réservation
/// </summary>
public class GetBookingPhotosUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Photo>> ExecuteAsync(long bookingId, long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var booking = await repositoryFactory.BookingRepository().FindAsync(bookingId);
        var listing = booking != null
            ? await repositoryFactory.ListingRepository().FindAsync(booking.ListingId)
            : null;

        CheckBusinessRules(user, userId, booking, listing);

        var photos = await repositoryFactory.PhotoRepository()
            .FindByConditionAsync(p => p.BookingId == bookingId);

        return photos.OrderBy(p => p.Index).ToList();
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

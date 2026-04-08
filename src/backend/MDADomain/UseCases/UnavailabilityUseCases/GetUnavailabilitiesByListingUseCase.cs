using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UnavailabilityUseCases;

/// <summary>
/// Use case pour récupérer les indisponibilités manuelles d'une annonce (réservé au propriétaire)
/// </summary>
public class GetUnavailabilitiesByListingUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Unavailability>> ExecuteAsync(long listingId, long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var listing = await repositoryFactory.ListingRepository().FindAsync(listingId);

        CheckBusinessRules(user, userId, listing);

        var unavailabilities = await repositoryFactory.UnavailabilityRepository()
            .FindByConditionAsync(u => u.ListingId == listingId);

        return unavailabilities.OrderBy(u => u.StartDate).ToList();
    }

    private static void CheckBusinessRules(User? user, long userId, Listing? listing)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (listing == null)
            throw new ListingNotFoundException();

        if (listing.OwnerId != userId)
            throw new UnauthorizedUnavailabilityAccessException();
    }
}

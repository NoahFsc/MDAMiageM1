using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UnavailabilityUseCases;

/// <summary>
/// Use case pour supprimer une indisponibilité
/// </summary>
public class DeleteUnavailabilityUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task ExecuteAsync(long unavailabilityId, long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var unavailability = await repositoryFactory.UnavailabilityRepository().FindAsync(unavailabilityId);
        var listing = unavailability != null
            ? await repositoryFactory.ListingRepository().FindAsync(unavailability.ListingId)
            : null;

        CheckBusinessRules(user, userId, unavailability, listing);

        await repositoryFactory.UnavailabilityRepository().DeleteAsync(unavailability!);
        await repositoryFactory.SaveChangesAsync();
    }

    private static void CheckBusinessRules(User? user, long userId, Unavailability? unavailability, Listing? listing)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (unavailability == null)
            throw new UnavailabilityNotFoundException();

        if (listing!.OwnerId != userId)
            throw new UnauthorizedUnavailabilityAccessException();
    }
}

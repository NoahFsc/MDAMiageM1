using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UnavailabilityUseCases;

/// <summary>
/// Use case pour mettre à jour une indisponibilité
/// </summary>
public class UpdateUnavailabilityUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Unavailability> ExecuteAsync(long unavailabilityId, long userId, UpdateUnavailabilityDto dto)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var unavailability = await repositoryFactory.UnavailabilityRepository().FindAsync(unavailabilityId);
        var listing = unavailability != null
            ? await repositoryFactory.ListingRepository().FindAsync(unavailability.ListingId)
            : null;

        CheckBusinessRules(user, userId, unavailability, listing, dto.StartDate, dto.EndDate);

        unavailability!.StartDate = dto.StartDate;
        unavailability.EndDate = dto.EndDate;

        await repositoryFactory.UnavailabilityRepository().UpdateAsync(unavailability);
        await repositoryFactory.SaveChangesAsync();
        return unavailability;
    }

    private static void CheckBusinessRules(User? user, long userId, Unavailability? unavailability, Listing? listing, DateTime startDate, DateTime endDate)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (unavailability == null)
            throw new UnavailabilityNotFoundException();

        if (listing!.OwnerId != userId)
            throw new UnauthorizedUnavailabilityAccessException();

        if (startDate >= endDate)
            throw new InvalidUnavailabilityDatesException();
    }
}

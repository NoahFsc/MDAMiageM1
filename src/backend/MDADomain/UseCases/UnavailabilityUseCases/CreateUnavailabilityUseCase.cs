using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UnavailabilityUseCases;

/// <summary>
/// Use case pour créer une indisponibilité manuelle sur une annonce
/// </summary>
public class CreateUnavailabilityUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Unavailability> ExecuteAsync(long userId, CreateUnavailabilityDto dto)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);
        var listing = await repositoryFactory.ListingRepository().FindAsync(dto.ListingId);

        CheckBusinessRules(user, userId, listing, dto.StartDate, dto.EndDate);

        var unavailability = new Unavailability
        {
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Listing = listing!,
            ListingId = dto.ListingId
        };

        var created = await repositoryFactory.UnavailabilityRepository().CreateAsync(unavailability);
        await repositoryFactory.SaveChangesAsync();
        return created;
    }

    private static void CheckBusinessRules(User? user, long userId, Listing? listing, DateTime startDate, DateTime endDate)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (listing == null)
            throw new ListingNotFoundException();

        if (listing.OwnerId != userId)
            throw new UnauthorizedUnavailabilityAccessException();

        if (startDate >= endDate)
            throw new InvalidUnavailabilityDatesException();
    }
}

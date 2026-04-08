using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Use case pour récupérer une annonce par son ID
/// </summary>
public class GetListingByIdUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Récupère une annonce par son ID
    /// </summary>
    /// <param name="listingId">ID de l'annonce</param>
    /// <returns>L'annonce trouvée</returns>
    public async Task<Listing> ExecuteAsync(long listingId)
    {
        IListingRepository listingRepository = repositoryFactory.ListingRepository();

        var listing = await listingRepository.FindAsync(listingId);
        return listing ?? throw new ListingNotFoundException($"Annonce avec l'ID {listingId} introuvable");
    }
}


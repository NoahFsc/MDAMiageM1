using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Use case pour récupérer les annonces d'un utilisateur
/// </summary>
public class GetListingsByUserUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Récupère les annonces d'un utilisateur
    /// </summary>
    /// <param name="userId">ID de l'utilisateur</param>
    /// <param name="includeNonActive">Si vrai, retourne tous les statuts (usage réservé au propriétaire)</param>
    /// <returns>Liste des annonces de l'utilisateur</returns>
    public async Task<List<Listing>> ExecuteAsync(long userId, bool includeNonActive = false)
    {
        IListingRepository listingRepository = repositoryFactory.ListingRepository();
        return includeNonActive
            ? await listingRepository.GetByUserIdAsync(userId)
            : await listingRepository.GetActiveByUserIdAsync(userId);
    }
}


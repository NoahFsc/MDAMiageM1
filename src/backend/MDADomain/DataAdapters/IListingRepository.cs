using MDADomain.Dtos;
using MDADomain.Entities;

namespace MDADomain.DataAdapters;

/// <summary>
/// Interface du repository pour l'entité Listing
/// </summary>
public interface IListingRepository : IRepository<Listing>
{
    /// <summary>
    /// Récupère une annonce sans tracking pour permettre les modifications
    /// </summary>
    /// <param name="id">Identifiant de l'annonce</param>
    /// <returns>L'annonce trouvée ou null</returns>
    Task<Listing?> FindAsNoTrackingAsync(long id);

    /// <summary>
    /// Récupère les annonces d'un utilisateur spécifique
    /// </summary>
    /// <param name="userId">Identifiant de l'utilisateur</param>
    /// <returns>Liste des annonces de l'utilisateur</returns>
    Task<List<Listing>> GetByUserIdAsync(long userId);

    /// <summary>
    /// Récupère les annonces actives
    /// </summary>
    /// <returns>Liste des annonces actives</returns>
    Task<List<Listing>> GetActiveListingsAsync();

    /// <summary>
    /// Récupère les annonces d'une catégorie spécifique
    /// </summary>
    /// <param name="categoryId">Identifiant de la catégorie</param>
    /// <returns>Liste des annonces de la catégorie</returns>
    Task<List<Listing>> GetByCategoryIdAsync(long categoryId);

    /// <summary>
    /// Récupère les annonces de type "Recherche"
    /// </summary>
    /// <returns>Liste des annonces de type Search</returns>
    Task<List<Listing>> GetSearchListingsAsync();

    /// <summary>
    /// Récupère les annonces de type "Classique" (offres)
    /// </summary>
    /// <returns>Liste des annonces de type Classic</returns>
    Task<List<Listing>> GetClassicListingsAsync();

    /// <summary>
    /// Récupère les annonces actives d'un utilisateur spécifique
    /// </summary>
    /// <param name="userId">Identifiant de l'utilisateur</param>
    /// <returns>Liste des annonces actives de l'utilisateur</returns>
    Task<List<Listing>> GetActiveByUserIdAsync(long userId);

    /// <summary>
    /// Filtre les annonces de type "Recherche" en fonction des critères spécifiés
    /// </summary>
    /// <param name="filter">Critères de filtrage</param>
    /// <returns>Liste des annonces de type "Recherche" correspondant aux critères</returns>
    Task<List<Listing>> SearchListingsAsync(ListingFilterDto filter);
}

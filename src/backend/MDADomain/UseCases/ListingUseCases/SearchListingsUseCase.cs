using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Cas d'utilisation pour la recherche d'annonces avec filtres.
/// Calcule la distance entre l'utilisateur connecté et le propriétaire de chaque annonce.
/// </summary>
public class SearchListingsUseCase(
    IRepositoryFactory repositoryFactory,
    IDistanceCalculatorService distanceCalculatorService)
{
    /// <summary>
    /// Recherche les annonces correspondant aux critères du filtre.
    /// Si <paramref name="userLat"/>/<paramref name="userLon"/> et <see cref="ListingFilterDto.MaxDistanceKm"/> sont fournis,
    /// calcule la distance pour chaque annonce et filtre celles dépassant le rayon demandé.
    /// La pagination est appliquée après le filtre distance (Page/PageSize dans le filtre).
    /// </summary>
    public async Task<PaginatedResultsDto<(Listing Listing, double? DistanceKm)>> ExecuteAsync(
        ListingFilterDto filter, double? userLat = null, double? userLon = null)
    {
        CheckBusinessRules(filter);

        var listings = await repositoryFactory.ListingRepository().SearchListingsAsync(filter);

        var sequence = listings
            .Select(l => (
                Listing: l,
                DistanceKm: (userLat.HasValue && userLon.HasValue && l.Owner.Latitude.HasValue && l.Owner.Longitude.HasValue)
                    ? distanceCalculatorService.CalculateDistance(userLat.Value, userLon.Value, l.Owner.Latitude.Value, l.Owner.Longitude.Value)
                    : (double?)null))
            .Where(t => filter.MaxDistanceKm == null
                     || (t.DistanceKm != null && t.DistanceKm <= filter.MaxDistanceKm));

        // Tri par distance uniquement si aucun critère de tri explicite n'est spécifié.
        // Sinon, le tri SQL effectué dans le repository est conservé.
        if (string.IsNullOrEmpty(filter.SortBy))
        {
            sequence = sequence
                .OrderBy(t => t.DistanceKm.HasValue ? 0 : 1)
                .ThenBy(t => t.DistanceKm);
        }

        var all        = sequence.ToList();
        var totalCount = all.Count;
        var items      = all
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return new PaginatedResultsDto<(Listing Listing, double? DistanceKm)>
        {
            Items      = items,
            TotalCount = totalCount,
            Page       = filter.Page,
            PageSize   = filter.PageSize,
        };
    }

    private static void CheckBusinessRules(ListingFilterDto filter)
    {
        if (filter == null)
            throw new InvalidListingFilterException("Le filtre de recherche ne peut pas être null.");

        if (filter.Query != null && filter.Query.Trim().Length < 1)
            throw new InvalidListingFilterException("La recherche textuelle doit contenir au moins 1 caractère.");

        if (filter.Query != null && filter.Query.Length > 100)
            throw new InvalidListingFilterException("La recherche textuelle ne peut pas dépasser 100 caractères.");

        if (filter.CategoryId.HasValue && filter.CategoryId.Value <= 0)
            throw new InvalidListingFilterException("L'identifiant de catégorie doit être un entier positif.");

        if (filter.MaxDistanceKm.HasValue && filter.MaxDistanceKm.Value <= 0)
            throw new InvalidListingFilterException("La distance maximale doit être un nombre positif.");

        if (filter.Page < 1)
            throw new InvalidListingFilterException("Le numéro de page doit être supérieur ou égal à 1.");

        if (filter.PageSize is < 1 or > 100)
            throw new InvalidListingFilterException("La taille de page doit être comprise entre 1 et 100.");
    }
}


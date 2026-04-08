using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;
using Microsoft.AspNetCore.Http;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Use case pour mettre à jour une annonce
/// </summary>
public class UpdateListingUseCase(IRepositoryFactory repositoryFactory, IImageService imageService)
{
    /// <summary>
    /// Met à jour une annonce existante
    /// </summary>
    /// <param name="listingId">ID de l'annonce à mettre à jour</param>
    /// <param name="userId">ID de l'utilisateur qui effectue la modification</param>
    /// <param name="title">Nouveau titre (optionnel)</param>
    /// <param name="details">Nouvelle description (optionnel)</param>
    /// <param name="categoryId">Nouvel ID de catégorie (optionnel)</param>
    /// <param name="status">Nouveau statut (optionnel)</param>
    /// <param name="depots">Nouveaux points de dépôt (optionnel)</param>
    /// <param name="timeslots">Nouveaux créneaux horaires (optionnel)</param>
    /// <param name="photos">Photos à ajouter (optionnel)</param>
    /// <param name="photoIdsToDelete">IDs des photos à supprimer (optionnel)</param>
    /// <param name="isAdmin">L'utilisateur est admin ou non</param>
    /// <returns>L'annonce mise à jour</returns>
    public async Task<Listing> ExecuteAsync(
        long listingId,
        long userId,
        string? title = null,
        string? details = null,
        long? categoryId = null,
        ListingStatus? status = null,
        List<DepotType>? depots = null,
        List<TimeslotType>? timeslots = null,
        IFormFile[]? photos = null,
        long[]? photoIdsToDelete = null,
        bool isAdmin = false)
    {
        IListingRepository listingRepository = repositoryFactory.ListingRepository();
        ICategoryRepository categoryRepository = repositoryFactory.CategoryRepository();
        IPhotoRepository photoRepository = repositoryFactory.PhotoRepository();

        // Vérifier que l'annonce existe (SANS TRACKING pour éviter conflit)
        var listing = await listingRepository.FindAsNoTrackingAsync(listingId);
        if (listing == null)
            throw new ListingNotFoundException($"Annonce avec l'ID {listingId} introuvable");

        // Vérifier que l'utilisateur est le propriétaire ou un admin
        if (listing.OwnerId != userId && !isAdmin)
            throw new UnauthorizedListingAccessException();

        await CheckBusinessRules(categoryRepository, title, details, categoryId, depots, timeslots);

        // Mettre à jour les champs du listing si fournis
        if (title != null || details != null || categoryId.HasValue || status.HasValue || depots != null || timeslots != null)
        {
            var updatedListing = new Listing
            {
                Id = listing.Id,
                Title = title ?? listing.Title,
                Details = details ?? listing.Details,
                Owner = listing.Owner,
                OwnerId = listing.OwnerId,
                Category = categoryId.HasValue
                    ? (await categoryRepository.FindAsync(categoryId.Value))!
                    : listing.Category,
                CategoryId = categoryId ?? listing.CategoryId,
                Type = listing.Type,
                Status = status ?? listing.Status,
                CreatedAt = listing.CreatedAt,
                Photos = listing.Photos,
                Depots = depots ?? listing.Depots,
                Timeslots = timeslots ?? listing.Timeslots
            };

            await listingRepository.UpdateAsync(updatedListing);
            await repositoryFactory.SaveChangesAsync();
        }

        // Supprimer les photos demandées (avant upload pour que l'index soit juste)
        if (photoIdsToDelete is { Length: > 0 } && listing.Photos != null)
        {
            var photosToDelete = listing.Photos
                .Where(p => photoIdsToDelete.Contains(p.Id))
                .ToList();

            foreach (var photo in photosToDelete)
            {
                await imageService.DeleteImageAsync(photo.Url);
                await photoRepository.DeleteAsync(photo.Id);
            }
            await repositoryFactory.SaveChangesAsync();
        }

        // Ajouter de nouvelles photos
        if (photos is { Length: > 0 })
        {
            // Recharger pour avoir le bon count après suppressions
            var currentListing = await listingRepository.FindAsync(listingId);
            var currentPhotosCount = currentListing?.Photos?.Count ?? 0;

            for (var i = 0; i < photos.Length; i++)
            {
                if (!imageService.IsValidImage(photos[i])) continue;
                var url = await imageService.UploadImageAsync(photos[i]);
                var photo = new Photo
                {
                    Url = url,
                    Index = currentPhotosCount + i,
                    ListingId = listingId
                };
                await photoRepository.CreateAsync(photo);
            }
        }

        // Recharger pour avoir l'état final
        var refreshedListing = await listingRepository.FindAsync(listingId);
        return refreshedListing!;
    }

    private static async Task CheckBusinessRules(
        ICategoryRepository categoryRepository,
        string? title,
        string? details,
        long? categoryId,
        List<DepotType>? depots,
        List<TimeslotType>? timeslots)
    {
        if (title != null && string.IsNullOrWhiteSpace(title))
            throw new InvalidListingTitleException();

        if (details != null && string.IsNullOrWhiteSpace(details))
            throw new InvalidListingDetailsException();

        if (depots is { Count: 0 })
            throw new InvalidListingDetailsException("Au moins un point de dépôt doit être sélectionné");

        if (timeslots is { Count: 0 })
            throw new InvalidListingDetailsException("Au moins un créneau horaire doit être sélectionné");

        if (categoryId.HasValue)
        {
            if (categoryId.Value <= 0)
                throw new InvalidListingCategoryException("L'ID de la catégorie doit être supérieur à 0");

            var category = await categoryRepository.FindAsync(categoryId.Value);
            if (category == null)
                throw new CategoryNotFoundException($"Catégorie avec l'ID {categoryId.Value} introuvable");
        }
    }
}




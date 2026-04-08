using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using Microsoft.AspNetCore.Http;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Use case pour créer une annonce
/// </summary>
public class CreateListingUseCase(IRepositoryFactory repositoryFactory, IImageService? imageService = null)
{
    /// <summary>
    /// Crée une nouvelle annonce
    /// </summary>
    /// <param name="title">Titre de l'annonce</param>
    /// <param name="details">Description de l'annonce</param>
    /// <param name="ownerId">ID du propriétaire</param>
    /// <param name="categoryId">ID de la catégorie</param>
    /// <param name="type">Type d'annonce (CLASSIC ou SEARCH)</param>
    /// <param name="depots">Points de dépôt préférés</param>
    /// <param name="timeslots">Créneaux horaires préférés</param>
    /// <param name="photos">Photos de l'annonce (optionnel)</param>
    /// <param name="status">Statut de l'annonce (par défaut PENDING)</param>
    /// <returns>L'annonce créée</returns>
    public async Task<Listing> ExecuteAsync(
        string title,
        string details,
        long ownerId,
        long categoryId,
        ListingType type,
        List<DepotType> depots,
        List<TimeslotType> timeslots,
        IFormFile[]? photos = null,
        ListingStatus status = ListingStatus.PENDING)
    {
        IListingRepository listingRepository = repositoryFactory.ListingRepository();
        IUserRepository userRepository = repositoryFactory.UserRepository();
        ICategoryRepository categoryRepository = repositoryFactory.CategoryRepository();
        IPhotoRepository photoRepository = repositoryFactory.PhotoRepository();

        await CheckBusinessRules(userRepository, categoryRepository, title, details, ownerId, categoryId, depots, timeslots);

        // Récupération du propriétaire et de la catégorie
        var owner = await userRepository.FindAsync(ownerId);
        var category = await categoryRepository.FindAsync(categoryId);

        var listing = new Listing
        {
            Title = title,
            Details = details,
            Owner = owner!,
            OwnerId = ownerId,
            Category = category!,
            CategoryId = categoryId,
            Type = type,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            Depots = depots,
            Timeslots = timeslots
        };

        var createdListing = await listingRepository.CreateAsync(listing);
        await repositoryFactory.SaveChangesAsync();

        // Gestion des photos si elles sont fournies
        if (photos is not { Length: > 0 } || imageService == null) return createdListing;
        for (var i = 0; i < photos.Length; i++)
        {
            if (!imageService.IsValidImage(photos[i])) continue;
            var url = await imageService.UploadImageAsync(photos[i]);
            var photo = new Photo
            {
                Url = url,
                Index = i,
                ListingId = createdListing.Id
            };
            await photoRepository.CreateAsync(photo);
        }
        await repositoryFactory.SaveChangesAsync();

        return createdListing;
    }

    private static async Task CheckBusinessRules(
        IUserRepository userRepository,
        ICategoryRepository categoryRepository,
        string title,
        string details,
        long ownerId,
        long categoryId,
        List<DepotType> depots,
        List<TimeslotType> timeslots)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidListingTitleException();

        if (string.IsNullOrWhiteSpace(details))
            throw new InvalidListingDetailsException();

        if (ownerId <= 0)
            throw new InvalidListingOwnerException("L'ID du propriétaire doit être supérieur à 0");

        if (categoryId <= 0)
            throw new InvalidListingCategoryException("L'ID de la catégorie doit être supérieur à 0");

        if (depots == null || depots.Count == 0)
            throw new InvalidListingDetailsException("Au moins un point de dépôt doit être sélectionné");

        if (timeslots == null || timeslots.Count == 0)
            throw new InvalidListingDetailsException("Au moins un créneau horaire doit être sélectionné");

        var owner = await userRepository.FindAsync(ownerId);
        if (owner == null)
            throw new UserNotFoundException($"Utilisateur avec l'ID {ownerId} introuvable");

        var category = await categoryRepository.FindAsync(categoryId);
        if (category == null)
            throw new CategoryNotFoundException($"Catégorie avec l'ID {categoryId} introuvable");
    }
}





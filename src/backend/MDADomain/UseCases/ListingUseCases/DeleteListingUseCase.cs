using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;

namespace MDADomain.UseCases.ListingUseCases;

/// <summary>
/// Use case pour supprimer une annonce
/// </summary>
public class DeleteListingUseCase(IRepositoryFactory repositoryFactory, IImageService imageService)
{
    /// <summary>
    /// Supprime une annonce et ses photos associées
    /// </summary>
    /// <param name="listingId">ID de l'annonce à supprimer</param>
    /// <param name="userId">ID de l'utilisateur qui effectue la suppression</param>
    /// <param name="isAdmin">L'utilisateur est admin ou non (optionnel, par défaut false)</param>
    public async Task ExecuteAsync(long listingId, long userId, bool isAdmin = false)
    {
        IListingRepository listingRepository = repositoryFactory.ListingRepository();
        IPhotoRepository photoRepository = repositoryFactory.PhotoRepository();

        // Vérifier que l'annonce existe
        var listing = await listingRepository.FindAsync(listingId);
        if (listing == null)
            throw new ListingNotFoundException($"Annonce avec l'ID {listingId} introuvable");

        // Vérifier que l'utilisateur est le propriétaire ou un admin
        if (listing.OwnerId != userId && !isAdmin)
            throw new UnauthorizedListingAccessException();

        // Supprimer toutes les photos associées
        if (listing.Photos != null && listing.Photos.Count != 0)
        {
            foreach (var photo in listing.Photos)
            {
                await imageService.DeleteImageAsync(photo.Url);
                await photoRepository.DeleteAsync(photo);
            }
        }

        // Supprimer l'annonce
        await listingRepository.DeleteAsync(listing);
        await repositoryFactory.SaveChangesAsync();
    }
}



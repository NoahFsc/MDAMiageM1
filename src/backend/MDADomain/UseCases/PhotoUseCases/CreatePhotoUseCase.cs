using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.PhotoExceptions;
using MDADomain.Exceptions.BookingExceptions;

namespace MDADomain.UseCases.PhotoUseCases;

/// <summary>
/// Use case pour créer une photo
/// </summary>
public class CreatePhotoUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Crée une nouvelle photo
    /// </summary>
    /// <param name="url">URL de la photo</param>
    /// <param name="index">Index de la photo (ordre d'affichage)</param>
    /// <param name="listingId">ID de l'annonce associée (optionnel)</param>
    /// <returns>La photo créée</returns>
    public async Task<Photo> ExecuteAsync(string url, int index, long? listingId = null, long? bookingId = null)
    {
        IPhotoRepository photoRepository = repositoryFactory.PhotoRepository();

        await CheckBusinessRules(url, index, listingId, bookingId);

        var photo = new Photo
        {
            Url = url,
            Index = index,
            ListingId = listingId,
            BookingId = bookingId
        };

        var createdPhoto = await photoRepository.CreateAsync(photo);
        await repositoryFactory.SaveChangesAsync();

        return createdPhoto;
    }

    private async Task CheckBusinessRules(string url, int index, long? listingId, long? bookingId)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new InvalidPhotoUrlException();

        if (index < 0)
            throw new InvalidPhotoIndexException();

        // Vérifier que le listing existe si un listingId est fourni
        if (listingId.HasValue)
        {
            var listingRepository = repositoryFactory.ListingRepository();
            var listing = await listingRepository.FindAsync(listingId.Value);
            if (listing == null)
                throw new ListingNotFoundException($"L'annonce avec l'ID {listingId.Value} n'existe pas");
        }

        // Vérifier que le booking existe si un bookingId est fourni
        if (bookingId.HasValue)
        {
            var bookingRepository = repositoryFactory.BookingRepository();
            var booking = await bookingRepository.FindAsync(bookingId.Value);
            if (booking == null)
                throw new BookingNotFoundException($"La réservation avec l'ID {bookingId.Value} n'existe pas");
        }
    }
}



using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using Microsoft.AspNetCore.Http;
using MDADomain.Exceptions.MessageExceptions;

namespace MDADomain.UseCases.BookingUseCases;

/// <summary>
/// Use case pour mettre à jour le statut d'une réservation.
/// Gère les transitions de statut, le suivi de prestation avec photos,
/// les transitions automatiques (CRON) et l'envoi de messages dans la conversation.
/// </summary>
public class UpdateBookingStatusUseCase(IRepositoryFactory repositoryFactory, IImageService imageService)
{
    public async Task<(Booking booking, Message transitionMessage)> ExecuteAsync(long bookingId, long userId, BookingStatus newStatus, IFormFile[]? photos = null)
    {
        var booking = await repositoryFactory.BookingRepository().FindAsync(bookingId);
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        await CheckBusinessRulesAsync(booking, user, userId);

        // Trouver la conversation liée au booking via le message
        var messages = await repositoryFactory.MessageRepository()
            .FindByConditionAsync(m => m.BookingId == bookingId);
        var message = messages.OrderBy(m => m.CreatedAt).FirstOrDefault();
        Conversation? conversation = message != null
            ? await repositoryFactory.ConversationRepository().FindAsync(message.ConversationId)
            : null;

        bool pendingProposedByOwner = conversation != null && message != null
            ? message.SenderId == conversation.Listing.OwnerId
            : false;

        await CheckConversationRulesAsync(conversation, userId, booking!.Status, newStatus, pendingProposedByOwner);

        // Vérifier et sauvegarder les photos si la transition l'exige
        if (RequiresPhotos(booking.Status, newStatus))
        {
            if (photos == null || photos.Length == 0)
            {
                throw new MissingBookingPhotosException();
            }

            await SaveBookingPhotosAsync(booking.Id, photos);
        }

        // Supprimer les anciennes photos si refus (retour à *_PHOTO_REQUIRED)
        if (IsPhotoRejection(booking.Status, newStatus))
        {
            await DeleteBookingPhotosAsync(booking.Id);
        }

        booking.Status = newStatus;
        await repositoryFactory.BookingRepository().UpdateAsync(booking);

        // Créer le message de transition et persister (l'Id sera généré après SaveChanges)
        var transitionMessage = await SendTransitionMessageAsync(booking, conversation!, userId);

        await repositoryFactory.SaveChangesAsync();
        return (booking, transitionMessage);
    }

    private static bool RequiresPhotos(BookingStatus currentStatus, BookingStatus newStatus)
    {
        return (currentStatus, newStatus) is
            (BookingStatus.CONFIRMED_PHOTO_REQUIRED, BookingStatus.CONFIRMED_PHOTO_SENT) or
            (BookingStatus.IN_PROGRESS_PHOTO_REQUIRED, BookingStatus.IN_PROGRESS_PHOTO_SENT);
    }

    private static bool IsPhotoRejection(BookingStatus currentStatus, BookingStatus newStatus)
    {
        return (currentStatus, newStatus) is
            (BookingStatus.CONFIRMED_PHOTO_SENT, BookingStatus.CONFIRMED_PHOTO_REQUIRED) or
            (BookingStatus.IN_PROGRESS_PHOTO_SENT, BookingStatus.IN_PROGRESS_PHOTO_REQUIRED);
    }

    private async Task DeleteBookingPhotosAsync(long bookingId)
    {
        var photoRepository = repositoryFactory.PhotoRepository();
        var existingPhotos = await photoRepository.FindByConditionAsync(p => p.BookingId == bookingId);
        foreach (var photo in existingPhotos)
        {
            await photoRepository.DeleteAsync(photo.Id);
        }
    }

    private async Task SaveBookingPhotosAsync(long bookingId, IFormFile[] photos)
    {
        var photoRepository = repositoryFactory.PhotoRepository();
        for (int i = 0; i < photos.Length; i++)
        {
            var url = await imageService.UploadImageAsync(photos[i]);
            var photo = new Photo
            {
                Url = url,
                Index = i,
                BookingId = bookingId
            };
            await photoRepository.CreateAsync(photo);
        }
    }

    /// <summary>
    /// Traite automatiquement les transitions de statut des réservations
    /// en fonction des dates de début et de fin (appelé par le CRON).
    /// </summary>
    /// <returns>Le nombre total de réservations mises à jour.</returns>
    public async Task<int> ProcessTransitionsAsync()
    {
        var today = DateTime.UtcNow.Date;
        int updatedCount = 0;

        var confirmedBookings = await repositoryFactory.BookingRepository()
            .FindByConditionAsync(b => b.Status == BookingStatus.CONFIRMED && b.StartDate == today);

        foreach (var booking in confirmedBookings)
        {
            booking.Status = BookingStatus.CONFIRMED_PHOTO_REQUIRED;
            await repositoryFactory.BookingRepository().UpdateAsync(booking);
            await SendSystemTransitionMessageAsync(booking,
                $"La prestation démarre le {booking.StartDate:dd/MM/yyyy}. Merci d'ajouter les photos avant prestation.");
        }
        updatedCount += confirmedBookings.Count;

        var inProgressBookings = await repositoryFactory.BookingRepository()
            .FindByConditionAsync(b => b.Status == BookingStatus.IN_PROGRESS && b.EndDate == today);

        foreach (var booking in inProgressBookings)
        {
            booking.Status = BookingStatus.IN_PROGRESS_PHOTO_REQUIRED;
            await repositoryFactory.BookingRepository().UpdateAsync(booking);
            await SendSystemTransitionMessageAsync(booking,
                $"La prestation s'est terminée le {booking.EndDate:dd/MM/yyyy}. Merci d'ajouter les photos après prestation.");
        }
        updatedCount += inProgressBookings.Count;

        if (updatedCount > 0)
        {
            await repositoryFactory.SaveChangesAsync();
        }

        return updatedCount;
    }

    private static string GetTransitionMessageContent(BookingStatus newStatus) => newStatus switch
    {
        BookingStatus.CONFIRMED => "La réservation a été confirmée.",
        BookingStatus.CONFIRMED_PHOTO_REQUIRED => "Photos avant prestation requises.",
        BookingStatus.CONFIRMED_PHOTO_SENT => "Photos avant prestation envoyées.",
        BookingStatus.REFUSED => "La réservation a été refusée.",
        BookingStatus.CANCELED => "La réservation a été annulée.",
        BookingStatus.IN_PROGRESS_PHOTO_REQUIRED => "Photos après prestation requises.",
        BookingStatus.IN_PROGRESS => "La prestation a démarré.",
        BookingStatus.IN_PROGRESS_PHOTO_SENT => "Photos après prestation envoyées.",
        BookingStatus.FINISHED => "La prestation a été validée par le propriétaire.",
        _ => "Le statut de la réservation a été mis à jour."
    };

    /// <summary>
    /// Crée et persiste le message de transition dans la conversation.
    /// Retourne le message créé (l'Id sera renseigné après SaveChanges).
    /// </summary>
    private async Task<Message> SendTransitionMessageAsync(Booking booking, Conversation conversation, long senderId)
    {
        var content = GetTransitionMessageContent(booking.Status);
        var msg = new Message
        {
            ConversationId = conversation.Id,
            Conversation = null!,
            SenderId = senderId,
            Sender = null!,
            Content = content,
            CreatedAt = DateTime.UtcNow,
            IsRead = false,
            BookingId = booking.Id,
            Booking = booking
        };

        await repositoryFactory.MessageRepository().CreateAsync(msg);
        conversation.UpdatedAt = DateTime.UtcNow;
        await repositoryFactory.ConversationRepository().UpdateAsync(conversation);
        return msg;
    }

    /// <summary>
    /// Envoie un message système dans la conversation lors d'une transition automatique (CRON).
    /// </summary>
    private async Task SendSystemTransitionMessageAsync(Booking booking, string content)
    {
        var messages = await repositoryFactory.MessageRepository()
            .FindByConditionAsync(m => m.BookingId == booking.Id);
        var existingMessage = messages.FirstOrDefault();
        if (existingMessage == null)
        {
            throw new MessageNotFoundException("Aucun message lié à cette réservation n'a été trouvé.");
        }

        var conversation = await repositoryFactory.ConversationRepository()
            .FindAsync(existingMessage.ConversationId);
        if (conversation == null)
        {
            throw new ConversationNotFoundException("Conversation introuvable pour la réservation.");
        }

        var msg = new Message
        {
            ConversationId = conversation.Id,
            Conversation = null!,
            SenderId = conversation.BorrowerId,
            Sender = null!,
            Content = content,
            CreatedAt = DateTime.UtcNow,
            IsRead = false,
            BookingId = booking.Id,
            Booking = booking
        };

        await repositoryFactory.MessageRepository().CreateAsync(msg);
        conversation.UpdatedAt = DateTime.UtcNow;
        await repositoryFactory.ConversationRepository().UpdateAsync(conversation);
    }

    private static async Task CheckBusinessRulesAsync(Booking? booking, User? user, long userId)
    {
        if (userId <= 0 || user == null)
        {
            throw new UserNotFoundException();
        }

        if (booking == null)
        {
            throw new BookingNotFoundException();
        }

        await Task.CompletedTask;
    }

    private static async Task CheckConversationRulesAsync(
        Conversation? conversation,
        long userId,
        BookingStatus currentStatus,
        BookingStatus newStatus,
        bool pendingProposedByOwner)
    {
        if (conversation == null)
        {
            throw new ConversationNotFoundException();
        }

        bool isOwner = conversation.Listing.OwnerId == userId;
        bool isBorrower = conversation.BorrowerId == userId;

        if (!isOwner && !isBorrower)
        {
            throw new UnauthorizedBookingAccessException();
        }

        ValidateStatusTransition(currentStatus, newStatus, isOwner, pendingProposedByOwner);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Valide les transitions de statut autorisées :
    /// - PENDING → CONFIRMED (propriétaire uniquement)
    /// - PENDING → REFUSED (propriétaire uniquement)
    /// - PENDING → CANCELED (emprunteur uniquement)
    /// - CONFIRMED → CANCELED (propriétaire ou emprunteur)
    /// - CONFIRMED_PHOTO_REQUIRED → CONFIRMED_PHOTO_SENT (propriétaire uniquement - photos avant prestation envoyées)
    /// - CONFIRMED_PHOTO_REQUIRED → CANCELED (propriétaire ou emprunteur - annulation avant démarrage)
    /// - CONFIRMED_PHOTO_SENT → IN_PROGRESS (emprunteur uniquement)
    /// - CONFIRMED_PHOTO_SENT → CONFIRMED_PHOTO_REQUIRED (emprunteur refuse les photos avant prestation)
    /// - IN_PROGRESS → IN_PROGRESS_PHOTO_REQUIRED (emprunteur uniquement - fin anticipée)
    /// - IN_PROGRESS_PHOTO_REQUIRED → IN_PROGRESS_PHOTO_SENT (emprunteur uniquement - photos après prestation)
    /// - IN_PROGRESS_PHOTO_SENT → FINISHED (propriétaire uniquement)
    /// - IN_PROGRESS_PHOTO_SENT → IN_PROGRESS_PHOTO_REQUIRED (propriétaire refuse les photos après prestation)
    /// - IN_PROGRESS_PHOTO_SENT → CANCELED (propriétaire uniquement - annulation forcée après refus photos retour)
    /// </summary>
    private static void ValidateStatusTransition(
        BookingStatus currentStatus,
        BookingStatus newStatus,
        bool isOwner,
        bool pendingProposedByOwner)
    {
        var isValid = (currentStatus, newStatus, isOwner) switch
        {
            (BookingStatus.PENDING, BookingStatus.CONFIRMED, true) => true,
            (BookingStatus.PENDING, BookingStatus.REFUSED, true) => true,
            (BookingStatus.PENDING, BookingStatus.CANCELED, false) => true,
            (BookingStatus.CONFIRMED, BookingStatus.CANCELED, true) => true,
            (BookingStatus.CONFIRMED, BookingStatus.CANCELED, false) => true,
            (BookingStatus.CONFIRMED_PHOTO_REQUIRED, BookingStatus.CONFIRMED_PHOTO_SENT, true) => true,
            (BookingStatus.CONFIRMED_PHOTO_REQUIRED, BookingStatus.CANCELED, true) => true,
            (BookingStatus.CONFIRMED_PHOTO_REQUIRED, BookingStatus.CANCELED, false) => true,
            (BookingStatus.CONFIRMED_PHOTO_SENT, BookingStatus.IN_PROGRESS, false) => true,
            (BookingStatus.CONFIRMED_PHOTO_SENT, BookingStatus.CONFIRMED_PHOTO_REQUIRED, false) => true,
            (BookingStatus.IN_PROGRESS, BookingStatus.IN_PROGRESS_PHOTO_REQUIRED, false) => true,
            (BookingStatus.IN_PROGRESS_PHOTO_REQUIRED, BookingStatus.IN_PROGRESS_PHOTO_SENT, false) => true,
            (BookingStatus.IN_PROGRESS_PHOTO_SENT, BookingStatus.FINISHED, true) => true,
            (BookingStatus.IN_PROGRESS_PHOTO_SENT, BookingStatus.IN_PROGRESS_PHOTO_REQUIRED, true) => true,
            (BookingStatus.IN_PROGRESS_PHOTO_SENT, BookingStatus.CANCELED, true) => true,
            _ => false
        };

        if (currentStatus == BookingStatus.PENDING && pendingProposedByOwner)
        {
            isValid = (newStatus, isOwner) switch
            {
                (BookingStatus.CONFIRMED, false) => true,
                (BookingStatus.REFUSED, false) => true,
                (BookingStatus.CANCELED, true) => true,
                _ => false
            };
        }

        if (!isValid)
        {
            throw new InvalidBookingStatusTransitionException();
        }
    }
}
